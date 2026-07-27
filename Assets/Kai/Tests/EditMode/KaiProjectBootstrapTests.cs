using System.Linq;
using System.Collections.Generic;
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

            var highDecoration = grid.transform.Find("High Decoration").GetComponent<Tilemap>();
            foreach (var position in new RectInt(14, -14, 8, 28).allPositionsWithin)
            {
                Assert.That(
                    highDecoration.HasTile(new Vector3Int(position.x, position.y, 0)),
                    Is.False,
                    $"Water must stay clear at {position}.");
            }

            var player = GameObject.Find("Player");
            Assert.That(player.transform.position, Is.EqualTo(new Vector3(-17f, -7f, 0f)));
            var playerRenderer = player.GetComponent<SpriteRenderer>();
            Assert.That(playerRenderer, Is.Not.Null);
            Assert.That(playerRenderer.sortingOrder, Is.EqualTo(10));
            var animator = player.GetComponent<KaiSpriteAnimator>();
            Assert.That(animator, Is.Not.Null);
            Assert.That(animator.CurrentFacing, Is.EqualTo(KaiFacing.Down));
            Assert.That(playerRenderer.sprite.name, Is.EqualTo("DownIdle"));
            var animatorSerialized = new SerializedObject(animator);
            foreach (var direction in new[] { "down", "up", "left", "right" })
            {
                var frames = animatorSerialized.FindProperty(direction);
                Assert.That(frames.arraySize, Is.EqualTo(3), direction);
                for (var frame = 0; frame < frames.arraySize; frame++)
                    Assert.That(frames.GetArrayElementAtIndex(frame).objectReferenceValue, Is.Not.Null, $"{direction}[{frame}]");
            }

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
            var catalog = AssertObjectReferenceAssigned(badgeSerialized, "catalog");
            var hero = AssertObjectReferenceAssigned(badgeSerialized, "hero");
            var nameplate = AssertObjectReferenceAssigned(badgeSerialized, "nameplate");
            var line = AssertObjectReferenceAssigned(badgeSerialized, "line");
            var recapPanelReference = AssertObjectReferenceAssigned(badgeSerialized, "recapPanel");
            var recap = AssertObjectReferenceAssigned(badgeSerialized, "recap");
            var recapToggleLabel = AssertObjectReferenceAssigned(badgeSerialized, "recapToggleLabel");
            var fade = AssertObjectReferenceAssigned(badgeSerialized, "fade");
            Assert.That(endingTitle.name, Is.EqualTo("Ending Title"));
            Assert.That(catalog.name, Is.EqualTo("EndingPresentationCatalog"));
            Assert.That(hero.name, Is.EqualTo("Hero Artwork"));
            Assert.That(nameplate.name, Is.EqualTo("Kai Nameplate"));
            Assert.That(line.name, Is.EqualTo("Cinematic Line"));
            Assert.That(recapPanelReference.name, Is.EqualTo("Recap Panel"));
            Assert.That(recap.name, Is.EqualTo("Recap"));
            Assert.That(recapToggleLabel.name, Is.EqualTo("Label"));
            Assert.That(fade.name, Is.EqualTo("Badge Content"));
            Assert.That(
                new[] { endingTitle, hero, nameplate, line, recapPanelReference, recap, recapToggleLabel }
                    .Distinct().Count(),
                Is.EqualTo(7));

            AssertGeneratedEndingCatalog();
            AssertGeneratedEpilogue(ui.transform.Find("Badge Content").GetComponent<RectTransform>());
            AssertReplayWiring(ui.transform);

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
                var pixelVisual = landmark.transform.Find("Visual/Pixel Visual");
                Assert.That(pixelVisual, Is.Not.Null, chapterIds[index]);
                Assert.That(pixelVisual.GetComponent<SpriteRenderer>().sprite, Is.Not.Null, chapterIds[index]);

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

            foreach (var oldName in new[]
                     {
                         "Dock", "Life Jacket Body", "Life Jacket Belt", "Bench Left", "Table Top",
                         "Watcher Sign", "Station Post", "Ring White", "Ring Red", "Ring Center"
                     })
                Assert.That(GameObject.Find($"World/Landmarks/ready-to-go/Visual/{oldName}") ??
                            GameObject.Find($"World/Landmarks/eyes-up/Visual/{oldName}") ??
                            GameObject.Find($"World/Landmarks/help-safely/Visual/{oldName}"), Is.Null, oldName);

            foreach (var treeName in new[] { "Tree Northwest", "Tree West", "Tree North", "Tree South" })
            {
                AssertSolidCollider(GameObject.Find($"World/Colliders/{treeName}"));
            }

            foreach (var rockName in new[] { "Rock West", "Rock Center" })
            {
                AssertSolidCollider(GameObject.Find($"World/Colliders/{rockName}"));
            }
            Assert.That(GameObject.Find("World/Colliders/Rock Shore"), Is.Null);

            foreach (var tileName in new[] { "Ground", "Path", "Water", "Tree", "Rock", "LowDecoration" })
            {
                var tile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile(tileName));
                Assert.That(tile, Is.Not.Null, tileName);
                Assert.That(tile.sprite, Is.Not.Null, tileName);
                Assert.That(tile.sprite.name, Is.EqualTo(tileName == "Path" ? "LakePath" : tileName));
                Assert.That(tile.colliderType, Is.EqualTo(Tile.ColliderType.None));
            }

            var pathTile = AssetDatabase.LoadAssetAtPath<Tile>(KaiWorldArtPaths.Tile("Path"));
            Assert.That(AssetDatabase.GetAssetPath(pathTile.sprite), Is.EqualTo(KaiWorldArtPaths.PathTexture));
            var pathImporter = AssetImporter.GetAtPath(KaiWorldArtPaths.PathTexture) as TextureImporter;
            Assert.That(pathImporter, Is.Not.Null);
            Assert.That(pathImporter.spriteImportMode, Is.EqualTo(SpriteImportMode.Multiple));
            Assert.That(pathImporter.spritePixelsPerUnit, Is.EqualTo(61f));
            Assert.That(pathImporter.filterMode, Is.EqualTo(FilterMode.Point));
        }

        private static void AssertGeneratedEndingCatalog()
        {
            const string catalogPath = "Assets/Kai/Content/EndingPresentationCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<EndingPresentationCatalog>(catalogPath);
            Assert.That(catalog, Is.Not.Null);

            var expected = new[]
            {
                new
                {
                    Outcome = EndingOutcome.PreparedProtector,
                    Title = "Prepared Protector",
                    Line = "Everything is checked. Now everyone can enjoy the lake with confidence.",
                    Description = "Kai tightens a life jacket beside organized safety gear at the dock.",
                    SpritePath = "Assets/Kai/Art/Original/Endings/PreparedProtector.png",
                    Accent = new Color32(246, 161, 58, 255)
                },
                new
                {
                    Outcome = EndingOutcome.ThoughtfulLakeSteward,
                    Title = "Thoughtful Lake Steward",
                    Line = "I'll keep watch until you're ready—and then we'll hand it over clearly.",
                    Description = "Kai watches the shoreline while trusted adults complete a clear watcher handoff.",
                    SpritePath = "Assets/Kai/Art/Original/Endings/ThoughtfulLakeSteward.png",
                    Accent = new Color32(78, 197, 165, 255)
                },
                new
                {
                    Outcome = EndingOutcome.HelpfulTrailGuide,
                    Title = "Helpful Trail Guide",
                    Line = "Call for help! Bring the ring—and everyone stays on shore.",
                    Description = "Kai directs helpers toward the phone and flotation ring while remaining ashore.",
                    SpritePath = "Assets/Kai/Art/Original/Endings/HelpfulTrailGuide.png",
                    Accent = new Color32(77, 142, 232, 255)
                },
                new
                {
                    Outcome = EndingOutcome.LakeSafeChampion,
                    Title = "LakeSafe Champion",
                    Line = "Prepared, watchful, and ready to help—that's how we make lake days better.",
                    Description = "Kai's group enjoys a prepared, supervised lake day with rescue equipment nearby.",
                    SpritePath = "Assets/Kai/Art/Original/Endings/LakeSafeChampion.png",
                    Accent = new Color32(242, 201, 76, 255)
                }
            };

            var sprites = new List<Sprite>();
            foreach (var item in expected)
            {
                var entry = catalog.Get(item.Outcome);
                Assert.That(entry.Title, Is.EqualTo(item.Title), item.Outcome.ToString());
                Assert.That(entry.Line, Is.EqualTo(item.Line), item.Outcome.ToString());
                Assert.That(entry.Description, Is.EqualTo(item.Description), item.Outcome.ToString());
                Assert.That(AssetDatabase.GetAssetPath(entry.Hero), Is.EqualTo(item.SpritePath));
                AssertColor(entry.Accent, item.Accent);
                sprites.Add(entry.Hero);
            }

            Assert.That(sprites, Has.Count.EqualTo(4));
            Assert.That(sprites.Distinct().Count(), Is.EqualTo(4));
        }

        private static void AssertGeneratedEpilogue(RectTransform badgeContent)
        {
            Assert.That(badgeContent.GetComponent<Image>(), Is.Not.Null);
            Assert.That(badgeContent.GetComponent<CanvasGroup>(), Is.Not.Null);
            Assert.That(badgeContent.GetComponent<CanvasGroupFade>(), Is.Not.Null);

            var requiredChildren = new[]
            {
                "Ending Title",
                "Hero Illustration",
                "Kai Nameplate",
                "Cinematic Line",
                "Recap Toggle",
                "Recap Panel",
                "Continue Exploring",
                "Replay"
            };
            foreach (var childName in requiredChildren)
                Assert.That(badgeContent.Find(childName), Is.Not.Null, childName);

            var heroFrame = badgeContent.Find("Hero Illustration").GetComponent<RectTransform>();
            Assert.That(heroFrame.GetComponent<RectMask2D>(), Is.Not.Null);
            Assert.That(heroFrame.anchorMin, Is.EqualTo(Vector2.zero));
            Assert.That(heroFrame.anchorMax, Is.EqualTo(Vector2.one));

            var heroArtwork = heroFrame.Find("Hero Artwork").GetComponent<Image>();
            Assert.That(heroArtwork.preserveAspect, Is.True);
            var heroFitter = heroArtwork.GetComponent<AspectRatioFitter>();
            Assert.That(heroFitter, Is.Not.Null);
            Assert.That(heroFitter.aspectMode, Is.EqualTo(AspectRatioFitter.AspectMode.EnvelopeParent));

            var recapPanel = badgeContent.Find("Recap Panel");
            Assert.That(recapPanel.gameObject.activeSelf, Is.False);
            Assert.That(recapPanel.GetComponent<Mask>(), Is.Not.Null);
            Assert.That(recapPanel.GetComponent<ScrollRect>(), Is.Not.Null);
            Assert.That(recapPanel.Find("Recap"), Is.Not.Null);

            var canvas = badgeContent.GetComponentInParent<Canvas>();
            var canvasRect = canvas.GetComponent<RectTransform>();
            var originalMode = canvas.renderMode;
            var originalSize = canvasRect.sizeDelta;
            canvas.renderMode = RenderMode.WorldSpace;
            foreach (var size in new[]
                     {
                         new Vector2(1920f, 1080f),
                         new Vector2(1680f, 1050f),
                         new Vector2(1440f, 1080f)
                     })
            {
                canvasRect.sizeDelta = size;
                Canvas.ForceUpdateCanvases();
                AssertEpilogueLayoutAtSize(badgeContent, size);
            }

            canvasRect.sizeDelta = originalSize;
            canvas.renderMode = originalMode;
        }

        private static void AssertReplayWiring(Transform ui)
        {
            var campaignReplay = ui.GetComponents<MonoBehaviour>()
                .SingleOrDefault(component => component.GetType().Name == "CampaignReplay");
            Assert.That(campaignReplay, Is.Not.Null);

            var epilogueReplay = ui.Find("Badge Content/Replay").GetComponent<Button>();
            Assert.That(epilogueReplay.onClick.GetPersistentEventCount(), Is.EqualTo(1));
            Assert.That(epilogueReplay.onClick.GetPersistentTarget(0), Is.SameAs(campaignReplay));
            Assert.That(epilogueReplay.onClick.GetPersistentMethodName(0), Is.EqualTo("Replay"));

            var narrationReplay = ui.Find("Story Bubble/Replay Button").GetComponent<Button>();
            var dialogue = ui.GetComponent<DialoguePanel>();
            Assert.That(narrationReplay.onClick.GetPersistentEventCount(), Is.EqualTo(1));
            Assert.That(narrationReplay.onClick.GetPersistentTarget(0), Is.SameAs(dialogue));
            Assert.That(narrationReplay.onClick.GetPersistentMethodName(0), Is.EqualTo("ReplayNarration"));
        }

        private static void AssertEpilogueLayoutAtSize(RectTransform badgeContent, Vector2 size)
        {
            var title = badgeContent.Find("Ending Title").GetComponent<RectTransform>();
            var hero = badgeContent.Find("Hero Illustration").GetComponent<RectTransform>();
            var nameplate = badgeContent.Find("Kai Nameplate").GetComponent<RectTransform>();
            var line = badgeContent.Find("Cinematic Line").GetComponent<RectTransform>();
            var toggle = badgeContent.Find("Recap Toggle").GetComponent<RectTransform>();
            var recapPanel = badgeContent.Find("Recap Panel").GetComponent<RectTransform>();
            var continueButton = badgeContent.Find("Continue Exploring").GetComponent<RectTransform>();
            var replayButton = badgeContent.Find("Replay").GetComponent<RectTransform>();

            foreach (var rect in new[]
                     {
                         title, hero, nameplate, line, toggle, recapPanel, continueButton, replayButton
                     })
            {
                Assert.That(IsInside(rect, badgeContent), Is.True, $"{rect.name} must fit {size}.");
            }

            Assert.That(hero.anchorMin, Is.EqualTo(Vector2.zero));
            Assert.That(hero.anchorMax, Is.EqualTo(Vector2.one));

            Assert.That(Overlaps(title, recapPanel), Is.False, $"Title/recap overlap at {size}.");
            Assert.That(Overlaps(line, toggle), Is.False, $"Line/toggle overlap at {size}.");
            Assert.That(Overlaps(line, continueButton), Is.False, $"Line/continue overlap at {size}.");
            Assert.That(Overlaps(line, replayButton), Is.False, $"Line/replay overlap at {size}.");
            Assert.That(Overlaps(continueButton, replayButton), Is.False, $"Action overlap at {size}.");
        }

        private static bool IsInside(RectTransform child, RectTransform parent)
        {
            var childCorners = new Vector3[4];
            var parentCorners = new Vector3[4];
            child.GetWorldCorners(childCorners);
            parent.GetWorldCorners(parentCorners);
            return childCorners.All(corner =>
                corner.x >= parentCorners[0].x - 0.01f &&
                corner.x <= parentCorners[2].x + 0.01f &&
                corner.y >= parentCorners[0].y - 0.01f &&
                corner.y <= parentCorners[2].y + 0.01f);
        }

        private static bool Overlaps(RectTransform first, RectTransform second)
        {
            var firstCorners = new Vector3[4];
            var secondCorners = new Vector3[4];
            first.GetWorldCorners(firstCorners);
            second.GetWorldCorners(secondCorners);
            return firstCorners[0].x < secondCorners[2].x &&
                   firstCorners[2].x > secondCorners[0].x &&
                   firstCorners[0].y < secondCorners[2].y &&
                   firstCorners[2].y > secondCorners[0].y;
        }

        private static void AssertGeneratedContent(StoryChapterAsset[] assets)
        {
            var chapters = assets
                .Select(asset => asset.ToDefinition())
                .ToArray();
            Assert.That(chapters, Has.All.Matches<StoryChapter>(chapter => chapter.Beats.Count == 2));

            var beats = chapters.SelectMany(chapter => chapter.Beats).ToArray();
            Assert.That(beats, Has.Length.EqualTo(6));
            foreach (var beat in beats)
            {
                Assert.That(beat.Choices, Has.Count.EqualTo(3));
                Assert.That(beat.Choices.Count(choice => choice.IsCorrect), Is.EqualTo(2));
                Assert.That(beat.Choices.Where(choice => choice.IsCorrect)
                    .Select(choice => choice.EndingTheme).Distinct().Count(), Is.EqualTo(2));
                Assert.That(beat.Choices.Single(choice => !choice.IsCorrect).EndingTheme,
                    Is.EqualTo(EndingTheme.None));
            }

            var counts = beats.SelectMany(beat => beat.Choices)
                .Where(choice => choice.IsCorrect)
                .GroupBy(choice => choice.EndingTheme)
                .ToDictionary(group => group.Key, group => group.Count());
            Assert.That(counts[EndingTheme.Prepared], Is.EqualTo(4));
            Assert.That(counts[EndingTheme.Steward], Is.EqualTo(4));
            Assert.That(counts[EndingTheme.Guide], Is.EqualTo(4));

            var beatsById = beats.ToDictionary(beat => beat.Id);
            Assert.That(beatsById.Keys, Is.EquivalentTo(new[]
            {
                "jacket-fit", "conditions-plan", "adult-watch", "watcher-handoff", "call", "reach-throw"
            }));

            AssertChoice(beatsById["jacket-fit"], "snug", "Put on and fasten the snug life jacket", true, "A snug, fastened life jacket is ready to help you float.", EndingTheme.Prepared);
            AssertChoice(beatsById["jacket-fit"], "fit-check", "Ask a trusted adult to check the fit and straps", true, "A trusted adult can help make sure every strap fits securely.", EndingTheme.Guide);
            AssertChoice(beatsById["jacket-fit"], "loose", "Wear it loose and leave the straps open", false, "Try again: a life jacket should be snug and fastened.", EndingTheme.None);

            AssertChoice(beatsById["conditions-plan"], "check-conditions", "Check the weather, water, and shoreline", true, "Noticing changing conditions helps everyone choose a safer plan.", EndingTheme.Steward);
            AssertChoice(beatsById["conditions-plan"], "adult-plan", "Agree on boundaries and the adult supervision plan", true, "A clear plan makes the lake day easier to enjoy safely.", EndingTheme.Prepared);
            AssertChoice(beatsById["conditions-plan"], "rush-in", "Rush in before checking or telling an adult", false, "Pause and check the conditions and adult plan first.", EndingTheme.None);

            AssertChoice(beatsById["adult-watch"], "named-watcher", "Ask a trusted adult to be the named watcher", true, "Naming the watcher makes responsibility clear.", EndingTheme.Guide);
            AssertChoice(beatsById["adult-watch"], "focused-watch", "Keep the watcher focused on swimmers and conditions", true, "Focused eyes can notice when a swimmer needs help.", EndingTheme.Steward);
            AssertChoice(beatsById["adult-watch"], "someone-watching", "Assume somebody is probably watching", false, "Try again: choose one trusted adult as the focused watcher.", EndingTheme.None);

            AssertChoice(beatsById["watcher-handoff"], "confirm-ready", "Wait for the next watcher to confirm they are ready", true, "Waiting for confirmation prevents a gap in supervision.", EndingTheme.Prepared);
            AssertChoice(beatsById["watcher-handoff"], "say-handoff", "Clearly say who is taking over the watch", true, "A clear handoff helps every adult know who is watching.", EndingTheme.Guide);
            AssertChoice(beatsById["watcher-handoff"], "walk-away", "Walk away without telling anyone", false, "The current watcher stays until another adult clearly takes over.", EndingTheme.None);

            AssertChoice(beatsById["call"], "call-adult", "Call loudly for a trusted adult and point out the emergency", true, "Clear directions help a trusted adult respond quickly.", EndingTheme.Guide);
            AssertChoice(beatsById["call"], "call-911", "Call 911 and report the location and situation", true, "Accurate details help trained responders reach the right place.", EndingTheme.Steward);
            AssertChoice(beatsById["call"], "jump-in", "Enter the water for a solo rescue", false, "Stay ashore and call a trusted adult or emergency services.", EndingTheme.None);

            AssertChoice(beatsById["reach-throw"], "throw-ring", "Throw a flotation ring from a stable spot", true, "Prepared rescue equipment can help without entering the water.", EndingTheme.Prepared);
            AssertChoice(beatsById["reach-throw"], "reach-pole", "Offer a long pole while staying ashore", true, "Reaching from shore helps while keeping Kai out of danger.", EndingTheme.Steward);
            AssertChoice(beatsById["reach-throw"], "swim-out", "Swim out to the person", false, "Do not enter the water. Reach or throw from shore.", EndingTheme.None);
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
