using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LakeSafe.Kai.Editor
{
    public static class KaiProjectBootstrap
    {
        public const string ScenePath = "Assets/Kai/Scenes/KaiLakeDayGraybox.unity";
        private const string ContentFolder = "Assets/Kai/Content";

        [MenuItem("LakeSafe/Generate Kai Graybox")]
        public static void Generate()
        {
            EnsureFolder("Assets/Kai", "Content");
            EnsureFolder("Assets/Kai", "Scenes");
            var ready = Upsert("ReadyToGo", "ready-to-go", "Ready to Go", new[]
            {
                Beat("jacket-fit", "Which life jacket is ready for the lake?",
                    Choice("snug", "The snug, buckled life jacket", true, "Yes. Snug and buckled keeps it in place."),
                    Choice("loose", "The loose life jacket", false, "Try again: a life jacket should be snug and buckled."))
            });
            var eyes = Upsert("EyesUp", "eyes-up", "Eyes Up", new[]
            {
                Beat("adult-watch", "Another child is near the water alone. What should Kai do?",
                    Choice("get-adult", "Get an attentive grown-up", true, "Right. An adult water-watcher keeps eyes on the water."),
                    Choice("go-alone", "Go into the water too", false, "Stay ashore and get an attentive grown-up."))
            });
            var help = Upsert("HelpSafely", "help-safely", "Help Safely", new[]
            {
                Beat("call", "Someone looks worried in the water. What comes first?",
                    Choice("call-help", "Call loudly for adult help", true, "Good. Call for help first."),
                    Choice("jump-in", "Jump into the water", false, "Stay on shore. Call for adult help.")),
                Beat("throw", "Help is coming. What can Kai do safely from shore?",
                    Choice("throw-ring", "Throw the floating ring", true, "Exactly. Throw flotation and stay on shore."),
                    Choice("swim-out", "Swim out to the person", false, "Do not enter the water. Throw flotation from shore."))
            });
            if (!File.Exists(ScenePath))
            {
                CreateScene(new[] { ready, eyes, help });
            }
            else
            {
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            }
            EnsureCameraFollow();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static StoryChapterAsset Upsert(string file, string id, string title, StoryChapterAsset.BeatData[] beats)
        {
            var path = $"{ContentFolder}/{file}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<StoryChapterAsset>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
                AssetDatabase.CreateAsset(asset, path);
            }
            asset.Configure(id, title, beats);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static StoryChapterAsset.BeatData Beat(string id, string prompt, params StoryChapterAsset.ChoiceData[] choices) => new StoryChapterAsset.BeatData(id, prompt, choices);
        private static StoryChapterAsset.ChoiceData Choice(string id, string label, bool correct, string feedback) => new StoryChapterAsset.ChoiceData(id, label, correct, feedback);

        private static void CreateScene(StoryChapterAsset[] chapters)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var world = new GameObject("World");
            CreateQuad("Grass", world.transform, new Vector3(0f, 0f, 2f), new Vector3(22f, 12f, 1f), new Color(0.48f, 0.72f, 0.46f));
            CreateQuad("Lake", world.transform, new Vector3(7f, 0f, 1f), new Vector3(8f, 12f, 1f), new Color(0.25f, 0.63f, 0.78f));
            var cameraObject = new GameObject("Main Camera", typeof(Camera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            cameraObject.GetComponent<Camera>().orthographic = true;
            cameraObject.GetComponent<Camera>().orthographicSize = 6f;
            cameraObject.transform.SetParent(world.transform);

            var player = CreateQuad("Player", null, new Vector3(-7f, 0f, 0f), Vector3.one, new Color(0.96f, 0.72f, 0.25f));
            var meshCollider = player.GetComponent<MeshCollider>();
            if (meshCollider != null) Object.DestroyImmediate(meshCollider);
            player.AddComponent<BoxCollider2D>();
            var body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            player.AddComponent<PlayerController>();

            var story = new GameObject("Story");
            var director = story.AddComponent<StoryDirector>();
            director.Configure(chapters);
            CreateZone(story.transform, director, chapters[0], new Vector2(-4f, 3f));
            CreateZone(story.transform, director, chapters[1], new Vector2(0f, -3f));
            CreateZone(story.transform, director, chapters[2], new Vector2(4f, 2f));

            var ui = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            ui.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var label = new GameObject("Instructions", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(ui.transform, false);
            var text = label.GetComponent<TextMeshProUGUI>();
            text.text = "KAI'S LAKE DAY  •  Move: WASD / arrows  •  Interact: Space / E";
            text.fontSize = 26;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            var rect = label.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.9f); rect.anchorMax = new Vector2(0.95f, 0.98f); rect.offsetMin = rect.offsetMax = Vector2.zero;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.companyName = "LakeSafe Initiative";
            PlayerSettings.productName = "Kai's Lake Day";
        }

        private static void EnsureCameraFollow()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var roots = scene.GetRootGameObjects();
            var player = roots.Single(root => root.name == "Player");
            var world = roots.Single(root => root.name == "World");
            var camera = world.GetComponentInChildren<Camera>();
            var follow = camera.GetComponent<CameraFollow>();
            if (follow == null)
            {
                follow = camera.gameObject.AddComponent<CameraFollow>();
            }
            follow.Configure(player.transform, new Vector3(0f, 0f, -10f));
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static GameObject CreateQuad(string name, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name; quad.transform.SetParent(parent); quad.transform.position = position; quad.transform.localScale = scale;
            var renderer = quad.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = new Material(Shader.Find("Unlit/Color")) { color = color };
            return quad;
        }

        private static void CreateZone(Transform parent, StoryDirector director, StoryChapterAsset chapter, Vector2 position)
        {
            var zone = new GameObject($"Zone - {chapter.ChapterId}", typeof(BoxCollider2D), typeof(InteractionZone));
            zone.transform.SetParent(parent); zone.transform.position = position;
            zone.GetComponent<BoxCollider2D>().isTrigger = true;
            zone.GetComponent<BoxCollider2D>().size = new Vector2(2f, 2f);
            zone.GetComponent<InteractionZone>().Configure(director, chapter.ChapterId);
        }

        private static void EnsureFolder(string parent, string name)
        {
            var path = $"{parent}/{name}";
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
        }
    }
}
