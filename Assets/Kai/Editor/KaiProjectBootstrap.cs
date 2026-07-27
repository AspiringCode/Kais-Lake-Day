using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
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
        private const string KaiTexturePath = "Assets/Kai/Art/Original/Kai/KaiExploration.png";
        private const string EndingCatalogPath = ContentFolder + "/EndingPresentationCatalog.asset";
        private static readonly string[] EndingTexturePaths =
        {
            "Assets/Kai/Art/Original/Endings/PreparedProtector.png",
            "Assets/Kai/Art/Original/Endings/ThoughtfulLakeSteward.png",
            "Assets/Kai/Art/Original/Endings/HelpfulTrailGuide.png",
            "Assets/Kai/Art/Original/Endings/LakeSafeChampion.png"
        };
        private static readonly string[] LandmarkTexturePaths =
        {
            "Assets/Kai/Art/Original/Landmarks/ReadyToGo.png",
            "Assets/Kai/Art/Original/Landmarks/EyesUp.png",
            "Assets/Kai/Art/Original/Landmarks/HelpSafely.png"
        };
        private static readonly string[] GeneratedRoots = { "World", "Player", "Story", "UI", "EventSystem" };
        private static readonly Color GrassColor = new Color(0.48f, 0.72f, 0.46f);

        [MenuItem("LakeSafe/Generate Kai Graybox")]
        public static void Generate()
        {
            EnsureFolder("Assets/Kai", "Content");
            EnsureFolder("Assets/Kai", "Scenes");
            var ready = Upsert("ReadyToGo", "ready-to-go", "Ready to Go", new[]
            {
                Beat("jacket-fit", "Which step helps Kai get the life jacket ready?",
                    Choice("snug", "Put on and fasten the snug life jacket", true,
                        "A snug, fastened life jacket is ready to help you float.", EndingTheme.Prepared),
                    Choice("fit-check", "Ask a trusted adult to check the fit and straps", true,
                        "A trusted adult can help make sure every strap fits securely.", EndingTheme.Guide),
                    Choice("loose", "Wear it loose and leave the straps open", false,
                        "Try again: a life jacket should be snug and fastened.", EndingTheme.None)),
                Beat("conditions-plan", "What should Kai check before anyone enters the water?",
                    Choice("check-conditions", "Check the weather, water, and shoreline", true,
                        "Noticing changing conditions helps everyone choose a safer plan.", EndingTheme.Steward),
                    Choice("adult-plan", "Agree on boundaries and the adult supervision plan", true,
                        "A clear plan makes the lake day easier to enjoy safely.", EndingTheme.Prepared),
                    Choice("rush-in", "Rush in before checking or telling an adult", false,
                        "Pause and check the conditions and adult plan first.", EndingTheme.None))
            });
            var eyes = Upsert("EyesUp", "eyes-up", "Eyes Up", new[]
            {
                Beat("adult-watch", "How can the group make sure swimmers are watched?",
                    Choice("named-watcher", "Ask a trusted adult to be the named watcher", true,
                        "Naming the watcher makes responsibility clear.", EndingTheme.Guide),
                    Choice("focused-watch", "Keep the watcher focused on swimmers and conditions", true,
                        "Focused eyes can notice when a swimmer needs help.", EndingTheme.Steward),
                    Choice("someone-watching", "Assume somebody is probably watching", false,
                        "Try again: choose one trusted adult as the focused watcher.", EndingTheme.None)),
                Beat("watcher-handoff", "The watcher needs a break. What should happen first?",
                    Choice("confirm-ready", "Wait for the next watcher to confirm they are ready", true,
                        "Waiting for confirmation prevents a gap in supervision.", EndingTheme.Prepared),
                    Choice("say-handoff", "Clearly say who is taking over the watch", true,
                        "A clear handoff helps every adult know who is watching.", EndingTheme.Guide),
                    Choice("walk-away", "Walk away without telling anyone", false,
                        "The current watcher stays until another adult clearly takes over.", EndingTheme.None))
            });
            var help = Upsert("HelpSafely", "help-safely", "Help Safely", new[]
            {
                Beat("call", "Someone looks worried in the water. How can Kai call for help?",
                    Choice("call-adult", "Call loudly for a trusted adult and point out the emergency", true,
                        "Clear directions help a trusted adult respond quickly.", EndingTheme.Guide),
                    Choice("call-911", "Call 911 and report the location and situation", true,
                        "Accurate details help trained responders reach the right place.", EndingTheme.Steward),
                    Choice("jump-in", "Enter the water for a solo rescue", false,
                        "Stay ashore and call a trusted adult or emergency services.", EndingTheme.None)),
                Beat("reach-throw", "Help is coming. What can Kai do safely from shore?",
                    Choice("throw-ring", "Throw a flotation ring from a stable spot", true,
                        "Prepared rescue equipment can help without entering the water.", EndingTheme.Prepared),
                    Choice("reach-pole", "Offer a long pole while staying ashore", true,
                        "Reaching from shore helps while keeping Kai out of danger.", EndingTheme.Steward),
                    Choice("swim-out", "Swim out to the person", false,
                        "Do not enter the water. Reach or throw from shore.", EndingTheme.None))
            });

            var endingCatalog = UpsertEndingPresentationCatalog();
            BuildScene(new[] { ready, eyes, help }, endingCatalog);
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

        private static StoryChapterAsset.ChoiceData Choice(
            string id,
            string label,
            bool correct,
            string feedback,
            EndingTheme endingTheme) =>
            new StoryChapterAsset.ChoiceData(id, label, correct, feedback, endingTheme);

        private static EndingPresentationCatalog UpsertEndingPresentationCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<EndingPresentationCatalog>(EndingCatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<EndingPresentationCatalog>();
                AssetDatabase.CreateAsset(catalog, EndingCatalogPath);
            }

            var sprites = EndingTexturePaths
                .Select(AssetDatabase.LoadAssetAtPath<Sprite>)
                .ToArray();
            if (sprites.Any(sprite => sprite == null))
                throw new System.InvalidOperationException(
                    "All four ending illustrations must be imported before generation.");

            catalog.Configure(new[]
            {
                new EndingPresentationCatalog.Entry(
                    EndingOutcome.PreparedProtector,
                    sprites[0],
                    "Prepared Protector",
                    "Everything is checked. Now everyone can enjoy the lake with confidence.",
                    "Kai tightens a life jacket beside organized safety gear at the dock.",
                    new Color32(246, 161, 58, 255)),
                new EndingPresentationCatalog.Entry(
                    EndingOutcome.ThoughtfulLakeSteward,
                    sprites[1],
                    "Thoughtful Lake Steward",
                    "I'll keep watch until you're ready—and then we'll hand it over clearly.",
                    "Kai watches the shoreline while trusted adults complete a clear watcher handoff.",
                    new Color32(78, 197, 165, 255)),
                new EndingPresentationCatalog.Entry(
                    EndingOutcome.HelpfulTrailGuide,
                    sprites[2],
                    "Helpful Trail Guide",
                    "Call for help! Bring the ring—and everyone stays on shore.",
                    "Kai directs helpers toward the phone and flotation ring while remaining ashore.",
                    new Color32(77, 142, 232, 255)),
                new EndingPresentationCatalog.Entry(
                    EndingOutcome.LakeSafeChampion,
                    sprites[3],
                    "LakeSafe Champion",
                    "Prepared, watchful, and ready to help—that's how we make lake days better.",
                    "Kai's group enjoys a prepared, supervised lake day with rescue equipment nearby.",
                    new Color32(242, 201, 76, 255))
            });
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static void BuildScene(
            StoryChapterAsset[] chapters,
            EndingPresentationCatalog endingCatalog)
        {
            var scene = File.Exists(ScenePath)
                ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RemoveGeneratedRoots(scene);

            var world = new GameObject("World");
            KaiTilemapWorldBuilder.EnsureTileAssets();
            KaiTilemapWorldBuilder.Build(world.transform, WorldBounds);
            var landmarks = CreateGroup("Landmarks", world.transform);
            var colliders = CreateGroup("Colliders", world.transform);
            CreateWorldColliders(colliders);
            CreateSceneryColliders(colliders);

            var player = CreatePlayer();
            var worldCamera = CreateCamera(world.transform, player.transform);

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

            CreateUi(
                director,
                guide,
                player.GetComponent<PlayerController>(),
                worldCamera,
                endingCatalog);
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

        private static GameObject CreatePlayer()
        {
            var player = new GameObject("Player");
            player.transform.position = PlayerStart;
            var renderer = player.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 10;
            var collider = player.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.75f, 0.45f);
            collider.offset = new Vector2(0f, -0.72f);
            var body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            player.AddComponent<PlayerController>();
            var animator = player.AddComponent<KaiSpriteAnimator>();
            animator.Configure(
                renderer,
                body,
                LoadKaiFrames("DownIdle", "DownWalk1", "DownWalk2"),
                LoadKaiFrames("UpIdle", "UpWalk1", "UpWalk2"),
                LoadKaiFrames("LeftIdle", "LeftWalk1", "LeftWalk2"),
                LoadKaiFrames("RightIdle", "RightWalk1", "RightWalk2"),
                6f);
            return player;
        }

        private static Camera CreateCamera(Transform world, Transform player)
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(CameraFollow));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(world, false);
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = GrassColor;
            camera.transparencySortMode = TransparencySortMode.CustomAxis;
            camera.transparencySortAxis = Vector3.up;
            cameraObject.GetComponent<CameraFollow>().Configure(player, new Vector3(0f, 0f, -10f), WorldBounds);
            return camera;
        }

        private static void CreateWorldColliders(Transform colliders)
        {
            CreateWall("Boundary Left", colliders, new Vector2(WorldBounds.xMin - 0.5f, WorldBounds.center.y), new Vector2(1f, WorldBounds.height));
            CreateWall("Boundary Right", colliders, new Vector2(WorldBounds.xMax + 0.5f, WorldBounds.center.y), new Vector2(1f, WorldBounds.height));
            CreateWall("Boundary Top", colliders, new Vector2(WorldBounds.center.x, WorldBounds.yMax + 0.5f), new Vector2(WorldBounds.width, 1f));
            CreateWall("Boundary Bottom", colliders, new Vector2(WorldBounds.center.x, WorldBounds.yMin - 0.5f), new Vector2(WorldBounds.width, 1f));
            CreateWall("Shoreline", colliders, new Vector2(18f, 0f), new Vector2(8f, 28f));
        }

        private static void CreateSceneryColliders(Transform colliders)
        {
            CreateSceneryCollider(
                colliders,
                "Tree Northwest",
                new Vector2(-19f, 9f),
                new Vector2(0f, -0.55f),
                new Vector2(0.7f, 1.5f));
            CreateSceneryCollider(
                colliders,
                "Tree West",
                new Vector2(-18f, -2f),
                new Vector2(0f, -0.55f),
                new Vector2(0.7f, 1.5f));
            CreateSceneryCollider(
                colliders,
                "Tree North",
                new Vector2(-5f, 10f),
                new Vector2(0f, -0.55f),
                new Vector2(0.7f, 1.5f));
            CreateSceneryCollider(
                colliders,
                "Tree South",
                new Vector2(5f, -10f),
                new Vector2(0f, -0.55f),
                new Vector2(0.7f, 1.5f));
            CreateSceneryCollider(
                colliders,
                "Rock West",
                new Vector2(-8f, -10f),
                Vector2.zero,
                new Vector2(1.4f, 0.9f) * 0.85f);
            CreateSceneryCollider(
                colliders,
                "Rock Center",
                new Vector2(5f, 8f),
                Vector2.zero,
                new Vector2(1.1f, 0.8f) * 0.85f);
        }

        private static void CreateSceneryCollider(
            Transform parent,
            string name,
            Vector2 position,
            Vector2 offset,
            Vector2 size)
        {
            var scenery = CreateGroup(name, parent);
            scenery.localPosition = position;
            CreateSolidCollider(scenery, offset, size);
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

        private static BoxCollider2D CreateSolidCollider(Transform parent, Vector2 offset, Vector2 size)
        {
            var solid = new GameObject("Solid Collider", typeof(BoxCollider2D));
            solid.transform.SetParent(parent, false);
            solid.transform.localPosition = offset;
            solid.isStatic = true;
            var collider = solid.GetComponent<BoxCollider2D>();
            collider.isTrigger = false;
            collider.size = size;
            return collider;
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
            var sortingGroup = visual.gameObject.AddComponent<SortingGroup>();
            sortingGroup.sortingOrder = 10;
            CreateLandmarkPixelVisual(visual, LandmarkTexturePaths[visualIndex]);

            if (visualIndex == 0) CreateSolidCollider(landmark.transform, new Vector2(0f, -0.5f), new Vector2(3.6f, 1.3f));
            else if (visualIndex == 1) CreateSolidCollider(landmark.transform, new Vector2(0f, -0.15f), new Vector2(3.6f, 1.45f));
            else CreateSolidCollider(landmark.transform, Vector2.zero, new Vector2(1.5f, 2.6f));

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

            var prompt = new GameObject("Interaction Prompt");
            prompt.transform.SetParent(landmark.transform, false);
            prompt.transform.localPosition = new Vector3(0f, 1.7f, -0.6f);

            var promptBacking = CreateQuad(
                "Prompt Backing",
                prompt.transform,
                Vector3.zero,
                new Vector3(4.8f, 0.9f, 1f),
                new Color(0.03f, 0.10f, 0.14f, 0.82f),
                true,
                "Sprites/Default");
            promptBacking.GetComponent<MeshRenderer>().sortingOrder = 19;

            var promptTextObject = new GameObject("Prompt Text", typeof(TextMeshPro));
            promptTextObject.transform.SetParent(prompt.transform, false);
            promptTextObject.transform.localPosition = new Vector3(0f, 0f, -0.05f);
            promptTextObject.transform.localScale = Vector3.one * 0.32f;
            var promptText = promptTextObject.GetComponent<TextMeshPro>();
            promptText.text = "E / Space - Explore";
            promptText.fontSize = 7f;
            promptText.alignment = TextAlignmentOptions.Center;
            promptText.color = Color.white;
            promptText.rectTransform.sizeDelta = new Vector2(14f, 2.8f);
            promptText.sortingOrder = 20;
            prompt.SetActive(false);

            var zoneObject = new GameObject("Interaction Zone", typeof(BoxCollider2D), typeof(InteractionZone));
            zoneObject.transform.SetParent(landmark.transform, false);
            var collider = zoneObject.GetComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(4.8f, 4.8f);

            var view = landmark.GetComponent<LandmarkView>();
            var zone = zoneObject.GetComponent<InteractionZone>();
            view.Configure(chapter.ChapterId, glow, completeCheck);
            zone.Configure(guide, chapter.ChapterId, anchor.transform, prompt);
            return view;
        }

        private static Sprite[] LoadKaiFrames(params string[] names)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(KaiTexturePath).OfType<Sprite>()
                .ToDictionary(sprite => sprite.name);
            return names.Select(name => sprites.TryGetValue(name, out var sprite)
                    ? sprite
                    : throw new InvalidDataException($"Missing Kai sprite slice '{name}' at {KaiTexturePath}."))
                .ToArray();
        }

        private static void CreateLandmarkPixelVisual(Transform visual, string texturePath)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(texturePath);
            if (sprite == null) throw new InvalidDataException($"Missing landmark sprite at {texturePath}.");
            var pixelVisual = new GameObject("Pixel Visual", typeof(SpriteRenderer));
            pixelVisual.transform.SetParent(visual, false);
            var renderer = pixelVisual.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 0;
        }

        private static void CreateUi(
            StoryDirector director,
            LandmarkGuide guide,
            PlayerController playerController,
            Camera worldCamera,
            EndingPresentationCatalog endingCatalog)
        {
            var ui = new GameObject(
                "UI",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            var canvas = ui.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = ui.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            ui.SetActive(false);

            var instructions = CreateText(
                "Instructions",
                ui.transform,
                "KAI'S LAKE DAY  -  Move: WASD / arrows  -  Interact: Space / E",
                26f,
                TextAlignmentOptions.Center);
            Stretch(instructions.rectTransform, new Vector2(0.15f, 0.91f), new Vector2(0.85f, 0.98f));

            var bubble = CreateImage("Story Bubble", ui.transform, new Color(0.05f, 0.16f, 0.22f, 0.96f));
            var bubbleRect = bubble.rectTransform;
            bubbleRect.anchorMin = bubbleRect.anchorMax = new Vector2(0.5f, 0.5f);
            bubbleRect.pivot = new Vector2(0.5f, 0.5f);
            bubbleRect.sizeDelta = new Vector2(720f, 480f);

            var landmarkLabel = CreateText(
                "Landmark Label",
                bubble.transform,
                "Kai's Lake Safety Challenge",
                30f,
                TextAlignmentOptions.Center);
            Stretch(landmarkLabel.rectTransform, new Vector2(0.05f, 0.82f), new Vector2(0.95f, 0.97f));

            var caption = CreateText("Caption", bubble.transform, string.Empty, 25f, TextAlignmentOptions.TopLeft);
            Stretch(caption.rectTransform, new Vector2(0.07f, 0.57f), new Vector2(0.93f, 0.81f));

            var choicesObject = new GameObject("Choices", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choicesObject.transform.SetParent(bubble.transform, false);
            var choicesRect = choicesObject.GetComponent<RectTransform>();
            Stretch(choicesRect, new Vector2(0.07f, 0.17f), new Vector2(0.93f, 0.56f));
            var choicesLayout = choicesObject.GetComponent<VerticalLayoutGroup>();
            choicesLayout.spacing = 8f;
            choicesLayout.childControlHeight = true;
            choicesLayout.childControlWidth = true;
            choicesLayout.childForceExpandHeight = false;
            choicesLayout.childForceExpandWidth = true;

            var choiceTemplate = CreateButton("Choice Button Template", choicesObject.transform, "Choice", 24f);
            var choiceLayout = choiceTemplate.gameObject.AddComponent<LayoutElement>();
            choiceLayout.minHeight = 56f;
            choiceLayout.preferredHeight = 56f;
            choiceTemplate.gameObject.SetActive(false);

            var actionButton = CreateButton("Action Button", bubble.transform, "Continue", 24f);
            Place(actionButton.GetComponent<RectTransform>(), new Vector2(0.80f, 0.09f), new Vector2(180f, 58f));
            var actionLabel = actionButton.GetComponentInChildren<TextMeshProUGUI>();
            actionButton.gameObject.SetActive(false);

            var replayButton = CreateButton("Replay Button", bubble.transform, "Replay", 24f);
            Place(replayButton.GetComponent<RectTransform>(), new Vector2(0.20f, 0.09f), new Vector2(180f, 58f));

            var muteToggle = CreateToggle("Mute Toggle", ui.transform, "Mute");
            Place(muteToggle.GetComponent<RectTransform>(), new Vector2(0.92f, 0.94f), new Vector2(150f, 54f));

            var badgeContent = CreateImage("Badge Content", ui.transform, new Color(0.025f, 0.075f, 0.11f, 1f));
            Stretch(badgeContent.rectTransform, Vector2.zero, Vector2.one);
            badgeContent.gameObject.AddComponent<CanvasGroup>();
            var badgeFade = badgeContent.gameObject.AddComponent<CanvasGroupFade>();

            var heroFrameObject = new GameObject("Hero Illustration", typeof(RectTransform), typeof(RectMask2D));
            heroFrameObject.transform.SetParent(badgeContent.transform, false);
            var heroFrame = heroFrameObject.GetComponent<RectTransform>();
            Stretch(heroFrame, Vector2.zero, Vector2.one);

            var hero = CreateImage("Hero Artwork", heroFrame, Color.white);
            hero.preserveAspect = true;
            var heroFitter = hero.gameObject.AddComponent<AspectRatioFitter>();
            heroFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            heroFitter.aspectRatio = 1672f / 941f;
            Stretch(hero.rectTransform, Vector2.zero, Vector2.one);

            var lowerPanel = CreateImage(
                "Epilogue Lower Panel",
                badgeContent.transform,
                new Color(0.02f, 0.08f, 0.12f, 0.98f));
            Stretch(lowerPanel.rectTransform, Vector2.zero, new Vector2(1f, 0.24f));

            var badgeTitle = CreateText(
                "Ending Title",
                badgeContent.transform,
                string.Empty,
                50f,
                TextAlignmentOptions.Center);
            Stretch(badgeTitle.rectTransform, new Vector2(0.05f, 0.895f), new Vector2(0.95f, 0.985f));

            var nameplate = CreateText(
                "Kai Nameplate",
                badgeContent.transform,
                "KAI",
                28f,
                TextAlignmentOptions.Left);
            nameplate.fontStyle = FontStyles.Bold;
            nameplate.characterSpacing = 8f;
            Stretch(nameplate.rectTransform, new Vector2(0.035f, 0.145f), new Vector2(0.18f, 0.225f));

            var cinematicLine = CreateText(
                "Cinematic Line",
                badgeContent.transform,
                string.Empty,
                27f,
                TextAlignmentOptions.MidlineLeft);
            Stretch(cinematicLine.rectTransform, new Vector2(0.035f, 0.025f), new Vector2(0.60f, 0.14f));

            var recapToggle = CreateButton(
                "Recap Toggle",
                badgeContent.transform,
                "What Kai learned",
                22f);
            Stretch(
                recapToggle.GetComponent<RectTransform>(),
                new Vector2(0.63f, 0.145f),
                new Vector2(0.79f, 0.225f));
            var recapToggleLabel = recapToggle.GetComponentInChildren<TextMeshProUGUI>();

            var recapPanel = CreateImage(
                "Recap Panel",
                badgeContent.transform,
                new Color(0.02f, 0.08f, 0.12f, 0.98f));
            Stretch(recapPanel.rectTransform, new Vector2(0.08f, 0.805f), new Vector2(0.92f, 0.885f));
            var recapMask = recapPanel.gameObject.AddComponent<Mask>();
            recapMask.showMaskGraphic = true;
            var recapScroll = recapPanel.gameObject.AddComponent<ScrollRect>();
            recapScroll.horizontal = false;
            recapScroll.vertical = true;
            recapScroll.movementType = ScrollRect.MovementType.Clamped;
            recapScroll.viewport = recapPanel.rectTransform;

            var recap = CreateText(
                "Recap",
                recapPanel.transform,
                string.Empty,
                21f,
                TextAlignmentOptions.TopLeft);
            recap.rectTransform.anchorMin = new Vector2(0f, 1f);
            recap.rectTransform.anchorMax = new Vector2(1f, 1f);
            recap.rectTransform.pivot = new Vector2(0.5f, 1f);
            recap.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            recap.rectTransform.sizeDelta = new Vector2(-28f, 300f);
            recapScroll.content = recap.rectTransform;

            var continueExploringButton = CreateButton(
                "Continue Exploring",
                badgeContent.transform,
                "Continue Exploring",
                22f);
            Stretch(
                continueExploringButton.GetComponent<RectTransform>(),
                new Vector2(0.63f, 0.035f),
                new Vector2(0.79f, 0.125f));

            var endingReplayButton = CreateButton(
                "Replay",
                badgeContent.transform,
                "Replay",
                22f);
            Stretch(
                endingReplayButton.GetComponent<RectTransform>(),
                new Vector2(0.81f, 0.035f),
                new Vector2(0.97f, 0.125f));

            var dialogue = ui.AddComponent<DialoguePanel>();
            var choices = ui.AddComponent<ChoicePanel>();
            var presenter = ui.AddComponent<StoryBubblePresenter>();
            var badge = ui.AddComponent<BadgeScreen>();
            var campaignReplay = ui.AddComponent<CampaignReplay>();
            var mute = ui.AddComponent<MuteToggle>();

            dialogue.Configure(director, caption);
            choices.Configure(director, choiceTemplate, choicesObject.transform);
            badge.Configure(
                badgeContent.gameObject,
                playerController,
                endingCatalog,
                hero,
                badgeTitle,
                nameplate,
                cinematicLine,
                recapPanel.gameObject,
                recap,
                recapToggleLabel,
                badgeFade);
            mute.Configure(muteToggle);
            presenter.Configure(
                director,
                guide,
                playerController,
                worldCamera,
                canvas,
                bubbleRect,
                dialogue,
                choices,
                actionButton,
                actionLabel,
                badge);
            UnityEventTools.AddPersistentListener(replayButton.onClick, dialogue.ReplayNarration);
            UnityEventTools.AddPersistentListener(recapToggle.onClick, badge.ToggleRecap);
            UnityEventTools.AddPersistentListener(continueExploringButton.onClick, badge.Dismiss);
            UnityEventTools.AddPersistentListener(endingReplayButton.onClick, campaignReplay.Replay);

            bubble.gameObject.SetActive(false);
            choiceTemplate.gameObject.SetActive(false);
            actionButton.gameObject.SetActive(false);
            recapPanel.gameObject.SetActive(false);
            badgeContent.gameObject.SetActive(false);
            ui.SetActive(true);
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            var imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(parent, false);
            var image = imageObject.GetComponent<Image>();
            image.color = color;
            return image;
        }

        private static TextMeshProUGUI CreateText(
            string name,
            Transform parent,
            string copy,
            float fontSize,
            TextAlignmentOptions alignment)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);
            var text = textObject.GetComponent<TextMeshProUGUI>();
            text.text = copy;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            return text;
        }

        private static Button CreateButton(string name, Transform parent, string label, float fontSize)
        {
            var image = CreateImage(name, parent, new Color(0.10f, 0.52f, 0.68f, 1f));
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var text = CreateText("Label", image.transform, label, fontSize, TextAlignmentOptions.Center);
            Stretch(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(12f, 8f));
            return button;
        }

        private static Toggle CreateToggle(string name, Transform parent, string label)
        {
            var toggleObject = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            toggleObject.transform.SetParent(parent, false);
            var background = CreateImage("Background", toggleObject.transform, new Color(0.08f, 0.20f, 0.25f, 0.95f));
            Stretch(background.rectTransform, Vector2.zero, Vector2.one);
            var checkmark = CreateImage("Checkmark", background.transform, new Color(0.20f, 0.85f, 0.42f, 1f));
            Stretch(checkmark.rectTransform, new Vector2(0.05f, 0.2f), new Vector2(0.25f, 0.8f));
            var text = CreateText("Label", toggleObject.transform, label, 24f, TextAlignmentOptions.Center);
            Stretch(text.rectTransform, new Vector2(0.28f, 0f), Vector2.one);
            var toggle = toggleObject.GetComponent<Toggle>();
            toggle.targetGraphic = background;
            toggle.graphic = checkmark;
            return toggle;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;
        }

        private static void Stretch(
            RectTransform rect,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 padding = default)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = padding;
            rect.offsetMax = -padding;
        }

        private static GameObject CreateQuad(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Color color,
            bool transparent = false,
            string shaderName = null)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = position;
            quad.transform.localScale = scale;
            var meshCollider = quad.GetComponent<MeshCollider>();
            if (meshCollider != null) Object.DestroyImmediate(meshCollider);
            var shader = Shader.Find(shaderName ?? (transparent ? "Unlit/Transparent" : "Unlit/Color"));
            quad.GetComponent<MeshRenderer>().sharedMaterial = new Material(shader) { color = color };
            return quad;
        }

        private static GameObject CreateYAxisSortedQuad(
            string name,
            Transform parent,
            Vector3 position,
            Vector3 scale,
            Color color,
            int sortingOrder)
        {
            var quad = CreateQuad(name, parent, position, scale, color, true, "Sprites/Default");
            quad.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
            return quad;
        }

        private static void EnsureFolder(string parent, string name)
        {
            var path = $"{parent}/{name}";
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, name);
        }
    }
}
