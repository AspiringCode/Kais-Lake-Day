using System.Linq;
using LakeSafe.Kai.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiProjectBootstrapTests
    {
        [Test]
        public void GenerateReconcilesTheExpandedGuidedWorldAndPreservesUnrelatedRoots()
        {
            KaiProjectBootstrap.Generate();

            var generatedScene = EditorSceneManager.OpenScene(KaiProjectBootstrap.ScenePath);
            var customRoot = new GameObject("Custom Root");
            EditorSceneManager.MoveGameObjectToScene(customRoot, generatedScene);
            EditorSceneManager.SaveScene(generatedScene);

            KaiProjectBootstrap.Generate();

            var assets = AssetDatabase.FindAssets("t:StoryChapterAsset", new[] { "Assets/Kai/Content" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<StoryChapterAsset>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToArray();
            Assert.That(assets.Select(asset => asset.ChapterId), Is.EquivalentTo(new[] { "ready-to-go", "eyes-up", "help-safely" }));
            AssertGeneratedContent(assets);

            var scene = EditorSceneManager.OpenScene(KaiProjectBootstrap.ScenePath);
            var roots = scene.GetRootGameObjects();
            Assert.That(roots.Count(root => root.name == "World"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "Player"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "Story"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "UI"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "EventSystem"), Is.EqualTo(1));
            Assert.That(roots.Any(root => root.name == "Custom Root"), Is.True);
            foreach (var root in scene.GetRootGameObjects().Where(root => root.name == "Custom Root"))
            {
                Object.DestroyImmediate(root);
            }
            EditorSceneManager.SaveScene(scene);

            var grid = GameObject.Find("World/Grid");
            Assert.That(grid, Is.Not.Null);
            Assert.That(grid.GetComponent<Grid>(), Is.Not.Null);

            foreach (var layerName in new[]
                     {
                         "Ground", "Path", "Water", "Low Decoration", "High Decoration"
                     })
            {
                var layer = grid.transform.Find(layerName);
                Assert.That(layer, Is.Not.Null, layerName);
                Assert.That(layer.GetComponent<Tilemap>(), Is.Not.Null, layerName);
                Assert.That(layer.GetComponent<TilemapRenderer>(), Is.Not.Null, layerName);
            }

            Assert.That(grid.transform.Find("Ground").GetComponent<TilemapRenderer>().sortingOrder, Is.EqualTo(0));
            Assert.That(grid.transform.Find("Path").GetComponent<TilemapRenderer>().sortingOrder, Is.EqualTo(1));
            Assert.That(grid.transform.Find("Water").GetComponent<TilemapRenderer>().sortingOrder, Is.EqualTo(2));
            Assert.That(grid.transform.Find("Low Decoration").GetComponent<TilemapRenderer>().sortingOrder, Is.EqualTo(3));
            var highDecorationRenderer = grid.transform.Find("High Decoration").GetComponent<TilemapRenderer>();
            Assert.That(highDecorationRenderer.sortingOrder, Is.EqualTo(10));
            Assert.That(highDecorationRenderer.mode, Is.EqualTo(TilemapRenderer.Mode.Individual));

            Assert.That(GameObject.Find("World/Ground/Grass"), Is.Null);
            Assert.That(GameObject.Find("World/Paths/Trail West"), Is.Null);
            Assert.That(GameObject.Find("World/Decorations/Tree West/Trunk"), Is.Null);

            var ground = grid.transform.Find("Ground").GetComponent<Tilemap>();
            Assert.That(ground.cellBounds.xMin, Is.EqualTo(-22));
            Assert.That(ground.cellBounds.xMax, Is.EqualTo(22));
            Assert.That(ground.cellBounds.yMin, Is.EqualTo(-14));
            Assert.That(ground.cellBounds.yMax, Is.EqualTo(14));

            var water = grid.transform.Find("Water").GetComponent<Tilemap>();
            foreach (var position in new RectInt(14, -14, 8, 28).allPositionsWithin)
            {
                Assert.That(water.HasTile(new Vector3Int(position.x, position.y, 0)), Is.True, position.ToString());
            }

            var player = GameObject.Find("Player");
            Assert.That(player.transform.position, Is.EqualTo(new Vector3(-17f, -7f, 0f)));
            Assert.That(player.GetComponent<MeshRenderer>().sortingOrder, Is.EqualTo(10));

            var follow = Object.FindFirstObjectByType<CameraFollow>();
            Assert.That(follow.UsesBounds, Is.True);
            Assert.That(follow.WorldBounds, Is.EqualTo(KaiProjectBootstrap.WorldBounds));
            follow.Refresh();
            var worldCamera = follow.GetComponent<Camera>();
            Assert.That(worldCamera.orthographicSize, Is.EqualTo(6f));
            Assert.That(worldCamera.transparencySortMode, Is.EqualTo(TransparencySortMode.CustomAxis));
            Assert.That(worldCamera.transparencySortAxis, Is.EqualTo(Vector3.up));

            Assert.That(Object.FindObjectsByType<LandmarkGuide>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<LandmarkView>(FindObjectsSortMode.None), Has.Length.EqualTo(3));
            Assert.That(Object.FindObjectsByType<InteractionZone>(FindObjectsSortMode.None), Has.Length.EqualTo(3));

            var presenters = Object.FindObjectsByType<StoryBubblePresenter>(FindObjectsSortMode.None);
            Assert.That(presenters, Has.Length.EqualTo(1));
            var presenter = presenters.Single();
            Assert.That(Object.FindObjectsByType<DialoguePanel>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<ChoicePanel>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<BadgeScreen>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<MuteToggle>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<GraphicRaycaster>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(
                Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
                    .Count(component => component.GetType().FullName == "UnityEngine.InputSystem.UI.InputSystemUIInputModule"),
                Is.EqualTo(1));

            var canvas = Object.FindFirstObjectByType<Canvas>();
            Assert.That(canvas.renderMode, Is.EqualTo(RenderMode.ScreenSpaceOverlay));
            var scaler = canvas.GetComponent<CanvasScaler>();
            Assert.That(scaler.uiScaleMode, Is.EqualTo(CanvasScaler.ScaleMode.ScaleWithScreenSize));
            Assert.That(scaler.referenceResolution, Is.EqualTo(new Vector2(1920f, 1080f)));

            var ui = GameObject.Find("UI");
            Assert.That(ui.transform.Find("Story Bubble").gameObject.activeSelf, Is.False);
            Assert.That(ui.transform.Find("Badge Content").gameObject.activeSelf, Is.False);
            Assert.That(ui.transform.Find("Instructions").gameObject.activeSelf, Is.True);

            var badge = Object.FindFirstObjectByType<BadgeScreen>();
            var badgeSerialized = new SerializedObject(badge);
            var endingTitle = AssertObjectReferenceAssigned(badgeSerialized, "title");
            var endingSummary = AssertObjectReferenceAssigned(badgeSerialized, "summary");
            var recap = AssertObjectReferenceAssigned(badgeSerialized, "recap");
            Assert.That(endingTitle.name, Is.EqualTo("Ending Title"));
            Assert.That(endingSummary.name, Is.EqualTo("Ending Summary"));
            Assert.That(recap.name, Is.EqualTo("Recap"));
            Assert.That(new[] { endingTitle, endingSummary, recap }.Distinct().Count(), Is.EqualTo(3));

            foreach (var propertyName in new[]
                     {
                         "director", "guide", "player", "worldCamera", "canvas", "bubble", "dialogue",
                         "choices", "actionButton", "actionLabel", "badge"
                     })
            {
                AssertObjectReferenceAssigned(presenter, propertyName);
            }

            foreach (var zone in Object.FindObjectsByType<InteractionZone>(FindObjectsSortMode.None))
            {
                AssertObjectReferenceAssigned(zone, "guide");
                AssertObjectReferenceAssigned(zone, "anchor");
                AssertObjectReferenceAssigned(zone, "prompt");
            }

            foreach (var colliderName in new[]
                     {
                         "Boundary Left", "Boundary Right", "Boundary Top", "Boundary Bottom", "Shoreline"
                     })
            {
                Assert.That(GameObject.Find($"World/Colliders/{colliderName}"), Is.Not.Null, colliderName);
            }

            var shoreline = GameObject.Find("World/Colliders/Shoreline").GetComponent<BoxCollider2D>();
            Assert.That(shoreline.bounds.min.x, Is.EqualTo(14f).Within(0.0001f));

            var chapterIds = new[] { "ready-to-go", "eyes-up", "help-safely" };
            var requiredChildren = new[]
            {
                "Visual", "Glow", "Complete Check", "Lesson Anchor", "Interaction Prompt", "Interaction Zone"
            };
            for (var index = 0; index < chapterIds.Length; index++)
            {
                var landmark = GameObject.Find($"World/Landmarks/{chapterIds[index]}");
                Assert.That(landmark, Is.Not.Null, $"Missing landmark {chapterIds[index]}.");
                Assert.That(landmark.transform.position, Is.EqualTo((Vector3)KaiProjectBootstrap.LandmarkPositions[index]));
                foreach (var childName in requiredChildren)
                {
                    Assert.That(landmark.transform.Find(childName), Is.Not.Null, $"{chapterIds[index]} is missing {childName}.");
                }

                Assert.That(
                    landmark.GetComponentsInChildren<Renderer>(true).Any(renderer => renderer.enabled),
                    Is.True,
                    $"{chapterIds[index]} must have a visible renderer.");
                Assert.That(
                    landmark.transform.Find("Visual").GetComponentsInChildren<MeshRenderer>(),
                    Has.All.Matches<MeshRenderer>(renderer => renderer.sortingOrder == 10),
                    $"{chapterIds[index]} visuals must share the high-decoration sorting order.");

                var prompt = landmark.transform.Find("Interaction Prompt");
                var promptText = prompt.Find("Prompt Text").GetComponent(GetTextMeshProType());
                Assert.That(promptText.transform.localScale, Is.EqualTo(Vector3.one * 0.32f));
                Assert.That(GetProperty<float>(promptText, "fontSize"), Is.EqualTo(7f));
                Assert.That(GetProperty<int>(promptText, "sortingOrder"), Is.EqualTo(20));
                var promptBacking = prompt.Find("Prompt Backing");
                Assert.That(promptBacking, Is.Not.Null);
                Assert.That(promptBacking.localScale, Is.EqualTo(new Vector3(4.8f, 0.9f, 1f)));
                var backingRenderer = promptBacking.GetComponent<MeshRenderer>();
                Assert.That(backingRenderer.sortingOrder, Is.EqualTo(19));
                AssertColor(
                    backingRenderer.sharedMaterial.color,
                    new Color(0.03f, 0.10f, 0.14f, 0.82f));
                Assert.That(prompt.gameObject.activeSelf, Is.False);

                var solid = landmark.transform.Find("Solid Collider").GetComponent<BoxCollider2D>();
                var trigger = landmark.transform.Find("Interaction Zone").GetComponent<BoxCollider2D>();
                Assert.That(solid.isTrigger, Is.False);
                Assert.That(trigger.isTrigger, Is.True);
                Assert.That(trigger.bounds.size.x, Is.GreaterThan(solid.bounds.size.x));
                Assert.That(trigger.bounds.size.y, Is.GreaterThan(solid.bounds.size.y));
            }

            foreach (var treeName in new[] { "Tree Northwest", "Tree West", "Tree North", "Tree South" })
            {
                AssertSolidCollider(GameObject.Find($"World/Colliders/{treeName}"));
            }

            foreach (var rockName in new[] { "Rock West", "Rock Center", "Rock Shore" })
            {
                AssertSolidCollider(GameObject.Find($"World/Colliders/{rockName}"));
            }

            foreach (var tileName in new[] { "Ground", "Path", "Water", "Tree", "Rock", "LowDecoration" })
            {
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile(tileName));
                Assert.That(tile, Is.Not.Null, tileName);
                Assert.That(tile.sprite, Is.Not.Null, tileName);
                Assert.That(tile.sprite.name, Is.EqualTo(tileName));
                Assert.That(tile.colliderType, Is.EqualTo(Tile.ColliderType.None));
            }
        }

        private static void AssertGeneratedContent(StoryChapterAsset[] assets)
        {
            var beats = assets
                .SelectMany(asset => asset.ToDefinition().Beats)
                .ToDictionary(beat => beat.Id);

            Assert.That(beats.Keys, Is.EquivalentTo(new[] { "jacket-fit", "adult-watch", "call", "throw" }));
            foreach (var beat in beats.Values)
            {
                Assert.That(beat.Choices, Has.Count.EqualTo(3), beat.Id);
                Assert.That(beat.Choices.Count(choice => choice.IsCorrect), Is.EqualTo(2), beat.Id);
                Assert.That(
                    beat.Choices.Where(choice => choice.IsCorrect).Select(choice => choice.EndingTheme).Distinct().Count(),
                    Is.EqualTo(2),
                    beat.Id);
                Assert.That(beat.Choices.Where(choice => choice.IsCorrect).Any(choice => choice.EndingTheme == EndingTheme.None), Is.False, beat.Id);
                Assert.That(beat.Choices.Where(choice => !choice.IsCorrect).All(choice => choice.EndingTheme == EndingTheme.None), Is.True, beat.Id);
            }

            AssertChoice(beats["jacket-fit"], "snug", "Wear a snug life jacket", true, "A snug life jacket helps keep you afloat.", EndingTheme.Prepared);
            AssertChoice(beats["jacket-fit"], "buddy-check", "Ask an adult to check the fit", true, "A fit check helps everyone get ready safely.", EndingTheme.Guide);
            AssertChoice(beats["jacket-fit"], "loose", "The loose life jacket", false, "Try again: a life jacket should be snug and buckled.", EndingTheme.None);

            AssertChoice(beats["adult-watch"], "take-turn", "Take turns as the focused watcher", true, "Taking turns helps one watcher stay focused on the water.", EndingTheme.Steward);
            AssertChoice(beats["adult-watch"], "get-adult", "Ask a trusted adult to watch", true, "A trusted adult can keep focused eyes on the water.", EndingTheme.Guide);
            AssertChoice(beats["adult-watch"], "go-alone", "Go into the water too", false, "Stay ashore and get an attentive grown-up.", EndingTheme.None);

            AssertChoice(beats["call"], "prepare-call", "Get the phone ready and call 911", true, "Preparing the call brings trained help quickly.", EndingTheme.Prepared);
            AssertChoice(beats["call"], "call-help", "Call loudly for adult help", true, "Calling first brings trained help.", EndingTheme.Guide);
            AssertChoice(beats["call"], "jump-in", "Jump into the water", false, "Stay on shore. Call for adult help.", EndingTheme.None);

            AssertChoice(beats["throw"], "throw-ring", "Throw the floating ring", true, "Throwing flotation helps from shore.", EndingTheme.Prepared);
            AssertChoice(beats["throw"], "reach-pole", "Pass a long pole from shore", true, "Reaching from shore can help without entering the water.", EndingTheme.Steward);
            AssertChoice(beats["throw"], "swim-out", "Swim out to the person", false, "Do not enter the water. Throw flotation from shore.", EndingTheme.None);
        }

        private static void AssertChoice(
            StoryBeat beat,
            string id,
            string label,
            bool isCorrect,
            string feedback,
            EndingTheme endingTheme)
        {
            var choice = beat.Choices.Single(item => item.Id == id);
            Assert.That(choice.Label, Is.EqualTo(label), id);
            Assert.That(choice.IsCorrect, Is.EqualTo(isCorrect), id);
            Assert.That(choice.Feedback, Is.EqualTo(feedback), id);
            Assert.That(choice.EndingTheme, Is.EqualTo(endingTheme), id);
        }

        private static void AssertSolidCollider(GameObject parent)
        {
            Assert.That(parent, Is.Not.Null);
            var solid = parent.transform.Find("Solid Collider");
            Assert.That(solid, Is.Not.Null, $"{parent.name} is missing Solid Collider.");
            Assert.That(solid.GetComponent<BoxCollider2D>().isTrigger, Is.False, parent.name);
        }

        private static System.Type GetTextMeshProType() =>
            System.Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro", true);

        private static T GetProperty<T>(Object target, string propertyName) =>
            (T)target.GetType().GetProperty(propertyName).GetValue(target);

        private static void AssertColor(Color actual, Color expected)
        {
            Assert.That(actual.r, Is.EqualTo(expected.r).Within(0.0001f));
            Assert.That(actual.g, Is.EqualTo(expected.g).Within(0.0001f));
            Assert.That(actual.b, Is.EqualTo(expected.b).Within(0.0001f));
            Assert.That(actual.a, Is.EqualTo(expected.a).Within(0.0001f));
        }

        private static Object AssertObjectReferenceAssigned(SerializedObject serialized, string propertyName)
        {
            var property = serialized.FindProperty(propertyName);
            Assert.That(property, Is.Not.Null, propertyName);
            Assert.That(property.objectReferenceValue, Is.Not.Null, propertyName);
            return property.objectReferenceValue;
        }

        private static void AssertObjectReferenceAssigned(Object target, string propertyName)
        {
            var serialized = new SerializedObject(target);
            AssertObjectReferenceAssigned(serialized, propertyName);
        }
    }
}
