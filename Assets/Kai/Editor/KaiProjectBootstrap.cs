using System.Collections.Generic;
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
        public static readonly Rect WorldBounds = new Rect(-22f, -14f, 44f, 28f);
        public static readonly Vector2 PlayerStart = new Vector2(-17f, -7f);
        public static readonly Vector2[] LandmarkPositions =
        {
            new Vector2(-13f, 6f),
            new Vector2(0f, -4f),
            new Vector2(11f, 5f)
        };

        private const string ContentFolder = "Assets/Kai/Content";
        private static readonly string[] GeneratedRoots = { "World", "Player", "Story", "UI", "EventSystem" };
        private static readonly Color GrassColor = new Color(0.48f, 0.72f, 0.46f);
        private static readonly Color LakeColor = new Color(0.25f, 0.63f, 0.78f);
        private static readonly Color PathColor = new Color(0.76f, 0.63f, 0.42f);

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

            BuildScene(new[] { ready, eyes, help });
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

        private static StoryChapterAsset.BeatData Beat(string id, string prompt, params StoryChapterAsset.ChoiceData[] choices) =>
            new StoryChapterAsset.BeatData(id, prompt, choices);

        private static StoryChapterAsset.ChoiceData Choice(string id, string label, bool correct, string feedback) =>
            new StoryChapterAsset.ChoiceData(id, label, correct, feedback);

        private static void BuildScene(StoryChapterAsset[] chapters)
        {
            var scene = File.Exists(ScenePath)
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RemoveGeneratedRoots(scene);

            var world = new GameObject("World");
            var ground = CreateGroup("Ground", world.transform);
            var paths = CreateGroup("Paths", world.transform);
            var decorations = CreateGroup("Decorations", world.transform);
            var landmarks = CreateGroup("Landmarks", world.transform);
            var colliders = CreateGroup("Colliders", world.transform);

            CreateGround(ground);
            CreatePaths(paths);
            CreateDecorations(decorations);

            var player = CreatePlayer();
            CreateCamera(world.transform, player.transform);
            CreateWorldColliders(colliders);

            var story = new GameObject("Story");
            var director = story.AddComponent<StoryDirector>();
            var guide = story.AddComponent<LandmarkGuide>();
            director.Configure(chapters);

            var views = new List<LandmarkView>();
            for (var index = 0; index < chapters.Length; index++)
            {
                views.Add(CreateLandmark(landmarks, guide, chapters[index], LandmarkPositions[index], index));
            }

            guide.Configure(
                director,
                chapters.Select(chapter => chapter.ChapterId).ToArray(),
                views.ToArray());

            CreateTemporaryUi();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            PlayerSettings.companyName = "LakeSafe Initiative";
            PlayerSettings.productName = "Kai's Lake Day";
        }

        private static void RemoveGeneratedRoots(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (GeneratedRoots.Contains(root.name)) Object.DestroyImmediate(root);
            }
        }

        private static Transform CreateGroup(string name, Transform parent)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        private static void CreateGround(Transform ground)
        {
            CreateQuad("Grass", ground, new Vector3(0f, 0f, 2f), new Vector3(44f, 28f, 1f), GrassColor);
            CreateQuad("Lake", ground, new Vector3(18f, 0f, 1f), new Vector3(8f, 28f, 1f), LakeColor);
        }

        private static void CreatePaths(Transform paths)
        {
            CreateRotatedQuad("Trail West", paths, new Vector3(-11f, -1f, 0.8f), new Vector3(18f, 2.2f, 1f), 25f, PathColor);
            CreateRotatedQuad("Trail South", paths, new Vector3(-1f, -5f, 0.8f), new Vector3(13f, 2.2f, 1f), -8f, PathColor);
            CreateRotatedQuad("Trail East", paths, new Vector3(7f, 0.5f, 0.8f), new Vector3(15f, 2.2f, 1f), 43f, PathColor);
        }

        private static void CreateDecorations(Transform decorations)
        {
            CreateTree(decorations, "Tree Northwest", new Vector2(-19f, 9f));
            CreateTree(decorations, "Tree West", new Vector2(-18f, -2f));
            CreateTree(decorations, "Tree North", new Vector2(-5f, 10f));
            CreateTree(decorations, "Tree South", new Vector2(5f, -10f));
            CreateRock(decorations, "Rock West", new Vector2(-8f, -10f), new Vector2(1.4f, 0.9f));
            CreateRock(decorations, "Rock Center", new Vector2(5f, 8f), new Vector2(1.1f, 0.8f));
            CreateRock(decorations, "Rock Shore", new Vector2(12f, -7f), new Vector2(1.5f, 0.8f));
            CreateSign(decorations, "Trail Sign", new Vector2(-6f, 2f));
            CreateSign(decorations, "Shore Sign", new Vector2(11f, -1f));
        }

        private static void CreateTree(Transform parent, string name, Vector2 position)
        {
            var tree = CreateGroup(name, parent);
            tree.localPosition = position;
            CreateQuad("Trunk", tree, new Vector3(0f, -0.65f, 0.3f), new Vector3(0.45f, 1.3f, 1f), new Color(0.38f, 0.22f, 0.12f));
            CreateQuad("Crown", tree, new Vector3(0f, 0.35f, 0.2f), new Vector3(2.2f, 2.2f, 1f), new Color(0.18f, 0.48f, 0.22f));
        }

        private static void CreateRock(Transform parent, string name, Vector2 position, Vector2 size)
        {
            CreateRotatedQuad(name, parent, new Vector3(position.x, position.y, 0.35f), new Vector3(size.x, size.y, 1f), -12f, new Color(0.45f, 0.47f, 0.45f));
        }

        private static void CreateSign(Transform parent, string name, Vector2 position)
        {
            var sign = CreateGroup(name, parent);
            sign.localPosition = position;
            CreateQuad("Post", sign, new Vector3(0f, -0.7f, 0.35f), new Vector3(0.25f, 1.5f, 1f), new Color(0.38f, 0.22f, 0.12f));
            CreateQuad("Board", sign, new Vector3(0f, 0.2f, 0.25f), new Vector3(1.6f, 0.8f, 1f), new Color(0.92f, 0.77f, 0.35f));
        }

        private static GameObject CreatePlayer()
        {
            var player = CreateQuad("Player", null, PlayerStart, Vector3.one, new Color(0.96f, 0.72f, 0.25f));
            player.AddComponent<BoxCollider2D>();
            var body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            player.AddComponent<PlayerController>();
            return player;
        }

        private static void CreateCamera(Transform world, Transform player)
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(CameraFollow));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(world, false);
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = GrassColor;
            cameraObject.GetComponent<CameraFollow>().Configure(player, new Vector3(0f, 0f, -10f), WorldBounds);
        }

        private static void CreateWorldColliders(Transform colliders)
        {
            CreateWall("Boundary Left", colliders, new Vector2(WorldBounds.xMin - 0.5f, WorldBounds.center.y), new Vector2(1f, WorldBounds.height));
            CreateWall("Boundary Right", colliders, new Vector2(WorldBounds.xMax + 0.5f, WorldBounds.center.y), new Vector2(1f, WorldBounds.height));
            CreateWall("Boundary Top", colliders, new Vector2(WorldBounds.center.x, WorldBounds.yMax + 0.5f), new Vector2(WorldBounds.width, 1f));
            CreateWall("Boundary Bottom", colliders, new Vector2(WorldBounds.center.x, WorldBounds.yMin - 0.5f), new Vector2(WorldBounds.width, 1f));
            CreateWall("Shoreline", colliders, new Vector2(18f, 0f), new Vector2(8f, 28f));
        }

        private static void CreateWall(string name, Transform parent, Vector2 center, Vector2 size)
        {
            var wall = new GameObject(name, typeof(BoxCollider2D));
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = center;
            wall.isStatic = true;
            var collider = wall.GetComponent<BoxCollider2D>();
            collider.isTrigger = false;
            collider.size = size;
        }

        private static LandmarkView CreateLandmark(
            Transform parent,
            LandmarkGuide guide,
            StoryChapterAsset chapter,
            Vector2 position,
            int visualIndex)
        {
            var landmark = new GameObject(chapter.ChapterId, typeof(LandmarkView));
            landmark.transform.SetParent(parent, false);
            landmark.transform.localPosition = position;

            var visual = CreateGroup("Visual", landmark.transform);
            if (visualIndex == 0) CreateLifeJacketDock(visual);
            else if (visualIndex == 1) CreateWatcherPicnicArea(visual);
            else CreateRescueRingStation(visual);

            var glow = CreateQuad(
                "Glow",
                landmark.transform,
                new Vector3(0f, 0f, 0.45f),
                new Vector3(4f, 4f, 1f),
                new Color(1f, 0.9f, 0.25f, 0.35f),
                true);
            glow.SetActive(false);

            var completeCheck = CreateQuad(
                "Complete Check",
                landmark.transform,
                new Vector3(1.4f, 1.6f, -0.5f),
                new Vector3(0.8f, 0.8f, 1f),
                new Color(0.2f, 0.78f, 0.3f));
            completeCheck.SetActive(false);

            var anchor = new GameObject("Lesson Anchor");
            anchor.transform.SetParent(landmark.transform, false);
            anchor.transform.localPosition = new Vector3(0f, 2.2f, 0f);

            var prompt = new GameObject("Interaction Prompt", typeof(TextMeshPro));
            prompt.transform.SetParent(landmark.transform, false);
            prompt.transform.localPosition = new Vector3(0f, 1.7f, -0.6f);
            prompt.transform.localScale = Vector3.one * 0.18f;
            var promptText = prompt.GetComponent<TextMeshPro>();
            promptText.text = "E / Space - Explore";
            promptText.fontSize = 4f;
            promptText.alignment = TextAlignmentOptions.Center;
            promptText.color = Color.white;
            promptText.rectTransform.sizeDelta = new Vector2(10f, 2f);

            var zoneObject = new GameObject("Interaction Zone", typeof(BoxCollider2D), typeof(InteractionZone));
            zoneObject.transform.SetParent(landmark.transform, false);
            var collider = zoneObject.GetComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(3f, 3f);

            var view = landmark.GetComponent<LandmarkView>();
            var zone = zoneObject.GetComponent<InteractionZone>();
            view.Configure(chapter.ChapterId, glow, completeCheck);
            zone.Configure(guide, chapter.ChapterId, anchor.transform, prompt);
            return view;
        }

        private static void CreateLifeJacketDock(Transform visual)
        {
            CreateQuad("Dock", visual, new Vector3(0f, -0.5f, 0f), new Vector3(3.6f, 1.3f, 1f), new Color(0.56f, 0.34f, 0.17f));
            CreateQuad("Life Jacket Body", visual, new Vector3(0f, 0.45f, -0.2f), new Vector3(1.5f, 1.7f, 1f), new Color(1f, 0.42f, 0.08f));
            CreateQuad("Life Jacket Belt", visual, new Vector3(0f, 0.25f, -0.3f), new Vector3(1.7f, 0.22f, 1f), new Color(0.18f, 0.18f, 0.18f));
        }

        private static void CreateWatcherPicnicArea(Transform visual)
        {
            var wood = new Color(0.49f, 0.28f, 0.13f);
            CreateQuad("Table Top", visual, new Vector3(0f, 0.3f, 0f), new Vector3(3.3f, 0.65f, 1f), wood);
            CreateQuad("Bench Left", visual, new Vector3(0f, -0.5f, 0.05f), new Vector3(3.6f, 0.4f, 1f), wood);
            CreateQuad("Watcher Sign", visual, new Vector3(0f, 1.3f, -0.2f), new Vector3(2.3f, 0.8f, 1f), new Color(1f, 0.82f, 0.2f));
        }

        private static void CreateRescueRingStation(Transform visual)
        {
            CreateQuad("Station Post", visual, new Vector3(0f, -0.55f, 0.05f), new Vector3(0.35f, 2.6f, 1f), Color.white);
            CreateQuad("Ring White", visual, new Vector3(0f, 0.55f, -0.1f), new Vector3(2.5f, 2.5f, 1f), Color.white);
            CreateQuad("Ring Red", visual, new Vector3(0f, 0.55f, -0.2f), new Vector3(2f, 2f, 1f), new Color(0.9f, 0.12f, 0.1f));
            CreateQuad("Ring Center", visual, new Vector3(0f, 0.55f, -0.3f), new Vector3(0.85f, 0.85f, 1f), GrassColor);
        }

        private static void CreateTemporaryUi()
        {
            var ui = new GameObject("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            ui.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var label = new GameObject("Instructions", typeof(RectTransform), typeof(TextMeshProUGUI));
            label.transform.SetParent(ui.transform, false);
            var text = label.GetComponent<TextMeshProUGUI>();
            text.text = "KAI'S LAKE DAY  -  Move: WASD / arrows  -  Interact: Space / E";
            text.fontSize = 26f;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            var rect = label.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.05f, 0.9f);
            rect.anchorMax = new Vector2(0.95f, 0.98f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static GameObject CreateRotatedQuad(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            float rotation,
            Color color)
        {
            var quad = CreateQuad(name, parent, position, scale, color);
            quad.transform.localRotation = Quaternion.Euler(0f, 0f, rotation);
            return quad;
        }

        private static GameObject CreateQuad(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Color color,
            bool transparent = false)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = position;
            quad.transform.localScale = scale;
            var meshCollider = quad.GetComponent<MeshCollider>();
            if (meshCollider != null) Object.DestroyImmediate(meshCollider);
            var shader = Shader.Find(transparent ? "Unlit/Transparent" : "Unlit/Color");
            quad.GetComponent<MeshRenderer>().sharedMaterial = new Material(shader) { color = color };
            return quad;
        }

        private static void EnsureFolder(string parent, string name)
        {
            var path = $"{parent}/{name}";
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
        }
    }
}
