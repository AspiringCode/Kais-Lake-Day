using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiPlayableLoopPlayModeTests
    {
        private const string SceneName = "KaiLakeDayGraybox";
        private static readonly string[] ObstacleSolidPaths =
        {
            "World/Colliders/Tree West/Solid Collider",
            "World/Colliders/Rock Center/Solid Collider",
            "World/Landmarks/ready-to-go/Solid Collider"
        };

        [UnityTest]
        public IEnumerator GeneratedSceneCompletesTheFullPlayableLoop()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var guide = SingleComponent<LandmarkGuide>();
            var director = SingleComponent<StoryDirector>();
            var presenter = SingleComponent<StoryBubblePresenter>();
            var badge = SingleComponent<BadgeScreen>();
            var player = SingleComponent<PlayerController>();
            var badgeContent = SingleObjectNamed("Badge Content");
            var hero = SingleObjectNamed("Hero Artwork").GetComponent<Image>();
            var title = SingleObjectNamed("Ending Title");
            var line = SingleObjectNamed("Cinematic Line");
            var recapPanel = SingleObjectNamed("Recap Panel");
            var recap = SingleObjectNamed("Recap");
            var readyView = Landmark("ready-to-go");
            var eyesView = Landmark("eyes-up");
            var helpView = Landmark("help-safely");
            var readyAnchor = LessonAnchor(readyView);
            var eyesAnchor = LessonAnchor(eyesView);
            var helpAnchor = LessonAnchor(helpView);

            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Waiting));

            Assert.That(guide.TryInteract("eyes-up", eyesAnchor), Is.False);
            Assert.That(player.ControlsEnabled, Is.False);
            presenter.ActivateAction();
            Assert.That(player.ControlsEnabled, Is.True);

            Assert.That(guide.TryInteract("ready-to-go", readyAnchor), Is.True);
            director.Submit("loose");
            presenter.ActivateAction();
            director.Submit("snug");
            presenter.ActivateAction();
            director.Submit("check-conditions");
            presenter.ActivateAction();

            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Waiting));

            Assert.That(guide.TryInteract("eyes-up", eyesAnchor), Is.True);
            director.Submit("focused-watch");
            presenter.ActivateAction();
            director.Submit("confirm-ready");
            presenter.ActivateAction();

            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Available));

            Assert.That(guide.TryInteract("help-safely", helpAnchor), Is.True);
            director.Submit("call-adult");
            presenter.ActivateAction();
            director.Submit("throw-ring");
            presenter.ActivateAction();

            Assert.That(badgeContent.activeSelf, Is.True);
            Assert.That(player.ControlsEnabled, Is.False);
            Assert.That(badge.CurrentPresentation.Outcome, Is.EqualTo(EndingOutcome.PreparedProtector));
            Assert.That(hero.sprite, Is.SameAs(badge.CurrentPresentation.Hero));
            Assert.That(hero.sprite.name, Is.EqualTo("PreparedProtector"));
            Assert.That(Text(title), Is.EqualTo("Prepared Protector"));
            Assert.That(
                Text(line),
                Is.EqualTo("Everything is checked. Now everyone can enjoy the lake with confidence."));
            Assert.That(recapPanel.activeSelf, Is.False);
            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Complete));

            var ending = director.ResolveEnding();
            Assert.That(ending.Choices.Select(choice => choice.ChoiceId), Is.EqualTo(new[]
            {
                "snug", "check-conditions", "focused-watch", "confirm-ready", "call-adult", "throw-ring"
            }));
            Assert.That(ending.Choices, Has.Count.EqualTo(6));
            Assert.That(ending.Choices.Any(choice => choice.ChoiceId == "loose"), Is.False);
            Assert.That(ending.Title, Is.EqualTo("Prepared Protector"));
            Assert.That(ending.Choices.Count(choice => choice.EndingTheme == EndingTheme.Prepared), Is.EqualTo(3));
            Assert.That(ending.Choices.Count(choice => choice.EndingTheme == EndingTheme.Steward), Is.EqualTo(2));
            Assert.That(ending.Choices.Count(choice => choice.EndingTheme == EndingTheme.Guide), Is.EqualTo(1));
            badge.ToggleRecap();
            Assert.That(recapPanel.activeSelf, Is.True);
            AssertRecapOrder(
                Text(recap),
                "Put on and fasten the snug life jacket",
                "Check the weather, water, and shoreline",
                "Keep the watcher focused on swimmers and conditions",
                "Wait for the next watcher to confirm they are ready",
                "Call loudly for a trusted adult and point out the emergency",
                "Throw a flotation ring from a stable spot");
            Assert.That(Text(recap), Does.Not.Contain("Wear it loose and leave the straps open"));

            var completeChecks = ObjectsNamed("Complete Check");
            Assert.That(completeChecks, Has.Count.EqualTo(3));
            Assert.That(completeChecks, Has.All.Matches<GameObject>(check => check.activeSelf));

            badge.Dismiss();
            Assert.That(player.ControlsEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator GeneratedSceneThreeChoiceLessonKeepsChoicesInsideBubbleAndClearOfReplay()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var guide = SingleComponent<LandmarkGuide>();
            var bubble = GameObject.Find("UI").transform.Find("Story Bubble").GetComponent<RectTransform>();
            var replay = bubble.Find("Replay Button").GetComponent<RectTransform>();
            var action = bubble.Find("Action Button").GetComponent<RectTransform>();

            Assert.That(guide.TryInteract("ready-to-go", LessonAnchor(Landmark("ready-to-go"))), Is.True);
            Canvas.ForceUpdateCanvases();
            yield return null;
            Canvas.ForceUpdateCanvases();

            var choices = bubble.Find("Choices").GetComponentsInChildren<Button>(false);
            Assert.That(choices, Has.Length.EqualTo(3));
            foreach (var choice in choices)
            {
                var choiceRect = choice.GetComponent<RectTransform>();
                Assert.That(IsInside(choiceRect, bubble), Is.True, $"{choice.name} must remain inside the Story Bubble.");
                Assert.That(Overlaps(choiceRect, replay), Is.False, $"{choice.name} must not overlap Replay.");
                Assert.That(Overlaps(choiceRect, action), Is.False, $"{choice.name} must not overlap the Action Button.");
            }
        }

        [UnityTest]
        public IEnumerator GeneratedEpilogueUsesFullScreenHeroBehindVisibleOverlayControls()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                Assert.Ignore(
                    "Game View resolution selection requires a graphics device; run this layout check from the Unity Editor.");
            }

            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var canvas = SingleComponent<Canvas>();
            var canvasRect = canvas.GetComponent<RectTransform>();
            var raycaster = SingleComponent<GraphicRaycaster>();
            var eventSystem = SingleComponent<EventSystem>();
            var badge = SingleComponent<BadgeScreen>();
            var player = SingleComponent<PlayerController>();
            var content = SingleObjectNamed("Badge Content").GetComponent<RectTransform>();
            var heroFrame = content.Find("Hero Illustration").GetComponent<RectTransform>();
            var hero = heroFrame.Find("Hero Artwork").GetComponent<Image>();
            var title = content.Find("Ending Title").GetComponent<RectTransform>();
            var nameplate = content.Find("Kai Nameplate").GetComponent<RectTransform>();
            var line = content.Find("Cinematic Line").GetComponent<RectTransform>();
            var toggle = content.Find("Recap Toggle").GetComponent<RectTransform>();
            var recapPanel = content.Find("Recap Panel").GetComponent<RectTransform>();
            var continueButton = content.Find("Continue Exploring").GetComponent<RectTransform>();
            var replayButton = content.Find("Replay").GetComponent<RectTransform>();
            var record = new SafeChoiceRecord(
                "ready-to-go",
                "jacket-fit",
                new StoryChoice(
                    "snug",
                    "Put on and fasten the snug life jacket",
                    true,
                    "A snug, fastened life jacket is ready to help you float.",
                    EndingTheme.Prepared));
            var expected = new[]
            {
                new
                {
                    Outcome = EndingOutcome.PreparedProtector,
                    Sprite = "PreparedProtector",
                    Title = "Prepared Protector",
                    Line = "Everything is checked. Now everyone can enjoy the lake with confidence."
                },
                new
                {
                    Outcome = EndingOutcome.ThoughtfulLakeSteward,
                    Sprite = "ThoughtfulLakeSteward",
                    Title = "Thoughtful Lake Steward",
                    Line = "I'll keep watch until you're ready—and then we'll hand it over clearly."
                },
                new
                {
                    Outcome = EndingOutcome.HelpfulTrailGuide,
                    Sprite = "HelpfulTrailGuide",
                    Title = "Helpful Trail Guide",
                    Line = "Call for help! Bring the ring—and everyone stays on shore."
                },
                new
                {
                    Outcome = EndingOutcome.LakeSafeChampion,
                    Sprite = "LakeSafeChampion",
                    Title = "LakeSafe Champion",
                    Line = "Prepared, watchful, and ready to help—that's how we make lake days better."
                }
            };

            Assert.That(canvas.renderMode, Is.EqualTo(RenderMode.ScreenSpaceOverlay));
            foreach (var size in new[]
                     {
                         new Vector2Int(1920, 1080),
                         new Vector2Int(1680, 1050),
                         new Vector2Int(1440, 1080)
                     })
            {
                var gameViewSize = GameViewSizeSelection.Select(size.x, size.y);
                try
                {
                    yield return null;
                    Canvas.ForceUpdateCanvases();
                    Assert.That(Screen.width, Is.EqualTo(size.x));
                    Assert.That(Screen.height, Is.EqualTo(size.y));
                    Assert.That(canvas.pixelRect.size, Is.EqualTo((Vector2)size));
                    TestContext.WriteLine(
                        $"Validated epilogue overlay at {Screen.width}x{Screen.height}; canvas {canvas.pixelRect.size}.");

                    foreach (var item in expected)
                    {
                        badge.Show(new CampaignEnding(
                            item.Outcome,
                            EndingTheme.Prepared,
                            "Legacy title",
                            "Legacy summary",
                            new[] { record }));
                        Canvas.ForceUpdateCanvases();
                        yield return null;

                        Assert.That(hero.sprite.name, Is.EqualTo(item.Sprite));
                        Assert.That(Text(title.gameObject), Is.EqualTo(item.Title));
                        Assert.That(Text(line.gameObject), Is.EqualTo(item.Line));
                        Assert.That(recapPanel.gameObject.activeSelf, Is.False);
                        Assert.That(player.ControlsEnabled, Is.False);

                        Assert.That(MatchesBounds(heroFrame, content), Is.True,
                            $"Hero Illustration must fill Badge Content at {Screen.width}x{Screen.height}.");
                        Assert.That(MatchesBounds(content, canvasRect), Is.True,
                            $"Badge Content must fill the root Canvas at {Screen.width}x{Screen.height}.");
                        Assert.That(MatchesScreenBounds(content), Is.True,
                            $"Badge Content must fill the screen at {Screen.width}x{Screen.height}.");
                        Assert.That(Covers(hero.rectTransform, heroFrame), Is.True,
                            $"{item.Sprite} must cover the full Hero Illustration frame at {Screen.width}x{Screen.height}.");

                        foreach (var rect in new[]
                                 {
                                     title, nameplate, line, toggle, recapPanel, continueButton, replayButton
                                 })
                        {
                            Assert.That(
                                IsInside(rect, content),
                                Is.True,
                                $"{rect.name} at {Screen.width}x{Screen.height}.");
                        }

                        foreach (var overlay in new[]
                                 {
                                     title, nameplate, line, toggle, recapPanel, continueButton, replayButton
                                 })
                        {
                            Assert.That(
                                RendersAbove(overlay, hero),
                                Is.True,
                                $"{overlay.name} must render above {item.Sprite} at {Screen.width}x{Screen.height}.");
                        }

                        AssertVisible(title);
                        AssertVisible(nameplate);
                        AssertVisible(line);
                        AssertButtonIsUsable(toggle);
                        AssertButtonIsUsable(continueButton);
                        AssertButtonIsUsable(replayButton);
                        AssertRaycastReachesButton(raycaster, eventSystem, toggle);
                        AssertRaycastReachesButton(raycaster, eventSystem, continueButton);
                        AssertRaycastReachesButton(raycaster, eventSystem, replayButton);

                        Click(toggle.GetComponent<Button>(), eventSystem);
                        Canvas.ForceUpdateCanvases();
                        yield return null;

                        Assert.That(recapPanel.gameObject.activeSelf, Is.True);
                        AssertVisible(recapPanel);
                        Assert.That(recapPanel.GetComponent<ScrollRect>().enabled, Is.True);
                        Assert.That(RendersAbove(recapPanel, hero), Is.True);

                        Click(continueButton.GetComponent<Button>(), eventSystem);
                        Assert.That(content.gameObject.activeSelf, Is.False);
                        Assert.That(player.ControlsEnabled, Is.True);
                    }
                }
                finally
                {
                    gameViewSize.Dispose();
                }
            }
        }

        [UnityTest]
        public IEnumerator GeneratedSceneCollidersKeepThePlayerInsideLandAndWorldBounds()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var player = SingleComponent<PlayerController>();
            var body = player.GetComponent<Rigidbody2D>();
            var shoreline = SingleObjectNamed("Shoreline").GetComponent<Collider2D>();
            player.enabled = false;

            body.position = new Vector2(-21f, 0f);
            body.linearVelocity = Vector2.left * 10f;
            yield return WaitForPhysicsSteps(10);

            Assert.That(body.position.x, Is.GreaterThan(-22f));

            body.position = new Vector2(13f, 0f);
            body.linearVelocity = Vector2.right * 10f;
            yield return WaitForPhysicsSteps(10);

            Assert.That(body.position.x, Is.LessThan(shoreline.bounds.min.x));
        }

        [UnityTest]
        public IEnumerator GeneratedSceneAutomaticallyUsesUnifiedTransparentYAxisSorting()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var worldCamera = SingleComponent<CameraFollow>().GetComponent<Camera>();
            Assert.That(worldCamera.transparencySortMode, Is.EqualTo(TransparencySortMode.CustomAxis));
            Assert.That(worldCamera.transparencySortAxis, Is.EqualTo(Vector3.up));

            var kaiRenderer = SingleObjectNamed("Player").GetComponent<SpriteRenderer>();
            Assert.That(kaiRenderer.sortingOrder, Is.EqualTo(10));
            AssertTransparent(kaiRenderer);

            var highDecoration = GameObject.Find("World/Grid/High Decoration").GetComponent<Renderer>();
            Assert.That(highDecoration.sortingOrder, Is.EqualTo(10));
            AssertTransparent(highDecoration);

            AssertLandmarkSorting("ready-to-go");
            AssertLandmarkSorting("eyes-up");
            AssertLandmarkSorting("help-safely");
        }

        [UnityTest]
        public IEnumerator GeneratedSceneObstacleSolidsStopKaiAtTheirVisibleFootprint()
        {
            foreach (var solidPath in ObstacleSolidPaths)
            {
                SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
                yield return null;

                var player = SingleComponent<PlayerController>();
                var playerCollider = player.GetComponent<Collider2D>();
                var body = player.GetComponent<Rigidbody2D>();
                var solid = GameObject.Find(solidPath).GetComponent<Collider2D>();
                Assert.That(solid, Is.Not.Null, $"Expected solid collider at {solidPath}.");

                player.enabled = false;
                body.position = new Vector2(
                    solid.bounds.min.x - playerCollider.bounds.extents.x - 0.05f,
                    solid.bounds.center.y - playerCollider.offset.y);
                body.linearVelocity = Vector2.right * 8f;
                Physics2D.SyncTransforms();
                yield return WaitForPhysicsSteps(10);

                Assert.That(playerCollider.bounds.max.x, Is.LessThanOrEqualTo(solid.bounds.min.x + 0.02f), solidPath);
            }
        }

        [UnityTest]
        public IEnumerator GeneratedSceneLandmarkPromptActivatesBeforeKaiTouchesItsSolidBody()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var player = SingleComponent<PlayerController>();
            var playerCollider = player.GetComponent<Collider2D>();
            var body = player.GetComponent<Rigidbody2D>();
            var landmark = GameObject.Find("World/Landmarks/ready-to-go");
            var solid = landmark.transform.Find("Solid Collider").GetComponent<Collider2D>();
            var trigger = landmark.transform.Find("Interaction Zone").GetComponent<Collider2D>();
            var prompt = landmark.transform.Find("Interaction Prompt").gameObject;
            Assert.That(solid, Is.Not.Null);
            Assert.That(trigger, Is.Not.Null);

            player.enabled = false;
            body.position = new Vector2(trigger.bounds.max.x - 0.1f, trigger.bounds.center.y);
            body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();

            Assert.That(prompt.activeSelf, Is.True);
            Assert.That(playerCollider.bounds.Intersects(solid.bounds), Is.False);
        }

        private static IEnumerator WaitForPhysicsSteps(int count)
        {
            for (var index = 0; index < count; index++)
            {
                yield return new WaitForFixedUpdate();
            }
        }

        private static bool IsInside(RectTransform child, RectTransform parent)
        {
            var childCorners = new Vector3[4];
            var parentCorners = new Vector3[4];
            child.GetWorldCorners(childCorners);
            parent.GetWorldCorners(parentCorners);
            return childCorners.All(corner =>
                corner.x >= parentCorners[0].x && corner.x <= parentCorners[2].x &&
                corner.y >= parentCorners[0].y && corner.y <= parentCorners[2].y);
        }

        private static bool Overlaps(RectTransform first, RectTransform second)
        {
            var firstCorners = new Vector3[4];
            var secondCorners = new Vector3[4];
            first.GetWorldCorners(firstCorners);
            second.GetWorldCorners(secondCorners);
            return firstCorners[0].x < secondCorners[2].x && firstCorners[2].x > secondCorners[0].x &&
                   firstCorners[0].y < secondCorners[2].y && firstCorners[2].y > secondCorners[0].y;
        }

        private static bool MatchesBounds(RectTransform first, RectTransform second)
        {
            var firstCorners = new Vector3[4];
            var secondCorners = new Vector3[4];
            first.GetWorldCorners(firstCorners);
            second.GetWorldCorners(secondCorners);
            const float tolerance = 0.01f;
            return Vector3.Distance(firstCorners[0], secondCorners[0]) <= tolerance &&
                   Vector3.Distance(firstCorners[2], secondCorners[2]) <= tolerance;
        }

        private static bool Covers(RectTransform cover, RectTransform covered)
        {
            var coverCorners = new Vector3[4];
            var coveredCorners = new Vector3[4];
            cover.GetWorldCorners(coverCorners);
            covered.GetWorldCorners(coveredCorners);
            const float tolerance = 0.01f;
            return coverCorners[0].x <= coveredCorners[0].x + tolerance &&
                   coverCorners[0].y <= coveredCorners[0].y + tolerance &&
                   coverCorners[2].x >= coveredCorners[2].x - tolerance &&
                   coverCorners[2].y >= coveredCorners[2].y - tolerance;
        }

        private static bool MatchesScreenBounds(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            const float tolerance = 0.01f;
            var min = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
            var max = RectTransformUtility.WorldToScreenPoint(null, corners[2]);
            return Mathf.Abs(min.x) <= tolerance &&
                   Mathf.Abs(min.y) <= tolerance &&
                   Mathf.Abs(max.x - Screen.width) <= tolerance &&
                   Mathf.Abs(max.y - Screen.height) <= tolerance;
        }

        private static bool RendersAbove(RectTransform overlay, Graphic hero)
        {
            var overlayGraphic = overlay.GetComponent<Graphic>();
            Assert.That(overlayGraphic, Is.Not.Null, $"Expected {overlay.name} to have a UI Graphic.");
            return overlay.GetSiblingIndex() > hero.transform.parent.GetSiblingIndex() &&
                   overlayGraphic.canvasRenderer.absoluteDepth > hero.canvasRenderer.absoluteDepth;
        }

        private static void AssertVisible(RectTransform rect)
        {
            var graphic = rect.GetComponent<Graphic>();
            Assert.That(graphic, Is.Not.Null, $"Expected {rect.name} to have a UI Graphic.");
            Assert.That(rect.gameObject.activeInHierarchy, Is.True, $"{rect.name} must be active.");
            Assert.That(graphic.enabled, Is.True, $"{rect.name} graphic must be enabled.");
            Assert.That(graphic.color.a, Is.GreaterThan(0f), $"{rect.name} must be visible.");
        }

        private static void AssertButtonIsUsable(RectTransform rect)
        {
            AssertVisible(rect);
            var button = rect.GetComponent<Button>();
            Assert.That(button, Is.Not.Null, $"Expected {rect.name} to have a Button.");
            Assert.That(button.interactable, Is.True, $"{rect.name} must remain interactable.");
        }

        private static void AssertRaycastReachesButton(
            GraphicRaycaster raycaster,
            EventSystem eventSystem,
            RectTransform buttonRect)
        {
            var pointer = new PointerEventData(eventSystem)
            {
                position = RectTransformUtility.WorldToScreenPoint(null, buttonRect.TransformPoint(buttonRect.rect.center))
            };
            var hits = new System.Collections.Generic.List<RaycastResult>();
            raycaster.Raycast(pointer, hits);
            Assert.That(hits, Is.Not.Empty, $"Expected a UI raycast target at {buttonRect.name}.");
            Assert.That(
                hits[0].gameObject.transform == buttonRect ||
                hits[0].gameObject.transform.IsChildOf(buttonRect),
                Is.True,
                $"{buttonRect.name} must be the front-most raycast target at its center.");
        }

        private static void Click(Button button, EventSystem eventSystem)
        {
            Assert.That(button, Is.Not.Null);
            button.OnPointerClick(new PointerEventData(eventSystem)
            {
                button = PointerEventData.InputButton.Left
            });
        }

        private static void AssertTransparent(Renderer renderer)
        {
            Assert.That(renderer.sharedMaterial, Is.Not.Null, renderer.name);
            Assert.That(
                renderer.sharedMaterial.renderQueue,
                Is.GreaterThanOrEqualTo((int)RenderQueue.Transparent),
                renderer.name);
        }

        private static void AssertLandmarkSorting(string chapterId)
        {
            var visual = GameObject.Find($"World/Landmarks/{chapterId}/Visual");
            var sortingGroup = visual.GetComponent<SortingGroup>();
            Assert.That(sortingGroup, Is.Not.Null, chapterId);
            Assert.That(sortingGroup.sortingOrder, Is.EqualTo(10), chapterId);
            var renderer = visual.transform.Find("Pixel Visual").GetComponent<SpriteRenderer>();
            Assert.That(renderer.sortingOrder, Is.EqualTo(0), chapterId);
            AssertTransparent(renderer);
        }

        private static void AssertRecapOrder(string recap, params string[] labels)
        {
            var previousIndex = -1;
            foreach (var label in labels)
            {
                var labelIndex = recap.IndexOf(label, System.StringComparison.Ordinal);
                Assert.That(labelIndex, Is.GreaterThan(previousIndex), $"Expected recap label: {label}");
                previousIndex = labelIndex;
            }
        }

        private static string Text(GameObject gameObject)
        {
            var text = gameObject.GetComponent("TextMeshProUGUI");
            Assert.That(text, Is.Not.Null, $"Expected {gameObject.name} to render with TextMeshProUGUI.");
            return (string)text.GetType().GetProperty("text").GetValue(text);
        }

        private static T SingleComponent<T>() where T : Component
        {
            var components = SceneObjects()
                .Select(gameObject => gameObject.GetComponent<T>())
                .Where(component => component != null)
                .ToArray();
            Assert.That(components, Has.Length.EqualTo(1), $"Expected exactly one {typeof(T).Name} in the generated scene.");
            return components[0];
        }

        private static LandmarkView Landmark(string chapterId)
        {
            var landmark = SingleObjectNamed(chapterId);
            var view = landmark.GetComponent<LandmarkView>();
            Assert.That(view, Is.Not.Null, $"Expected {chapterId} to have a LandmarkView.");
            return view;
        }

        private static Transform LessonAnchor(LandmarkView view)
        {
            var anchor = view.transform.Find("Lesson Anchor");
            Assert.That(anchor, Is.Not.Null, $"Expected {view.ChapterId} to have a Lesson Anchor.");
            return anchor;
        }

        private static GameObject SingleObjectNamed(string name)
        {
            var objects = ObjectsNamed(name);
            Assert.That(objects, Has.Count.EqualTo(1), $"Expected exactly one scene object named {name}.");
            return objects[0];
        }

        private static System.Collections.Generic.List<GameObject> ObjectsNamed(string name) =>
            SceneObjects().Where(gameObject => gameObject.name == name).ToList();

        private static GameObject[] SceneObjects() =>
            SceneManager.GetActiveScene()
                .GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(transform => transform.gameObject)
                .ToArray();

        private sealed class GameViewSizeSelection : System.IDisposable
        {
            private readonly object group;
            private readonly object gameView;
            private readonly System.Reflection.PropertyInfo selectedSizeIndex;
            private readonly int customSizeIndex;
            private readonly int previousSizeIndex;

            private GameViewSizeSelection(
                object group,
                object gameView,
                System.Reflection.PropertyInfo selectedSizeIndex,
                int customSizeIndex,
                int previousSizeIndex)
            {
                this.group = group;
                this.gameView = gameView;
                this.selectedSizeIndex = selectedSizeIndex;
                this.customSizeIndex = customSizeIndex;
                this.previousSizeIndex = previousSizeIndex;
            }

            public static GameViewSizeSelection Select(int width, int height)
            {
                const System.Reflection.BindingFlags instanceFlags =
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic;
                const System.Reflection.BindingFlags staticFlags =
                    System.Reflection.BindingFlags.Static |
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.FlattenHierarchy;
                var editorAssemblies = System.AppDomain.CurrentDomain.GetAssemblies();
                var sizesType = editorAssemblies
                    .Select(assembly => assembly.GetType("UnityEditor.GameViewSizes"))
                    .First(type => type != null);
                var groupType = editorAssemblies
                    .Select(assembly => assembly.GetType("UnityEditor.GameViewSizeGroupType"))
                    .First(type => type != null);
                var sizeType = editorAssemblies
                    .Select(assembly => assembly.GetType("UnityEditor.GameViewSize"))
                    .First(type => type != null);
                var sizeKindType = editorAssemblies
                    .Select(assembly => assembly.GetType("UnityEditor.GameViewSizeType"))
                    .First(type => type != null);
                var viewType = editorAssemblies
                    .Select(assembly => assembly.GetType("UnityEditor.GameView"))
                    .First(type => type != null);
                var editorWindowType = editorAssemblies
                    .Select(assembly => assembly.GetType("UnityEditor.EditorWindow"))
                    .First(type => type != null);

                var sizes = sizesType.GetProperty("instance", staticFlags).GetValue(null);
                var standalone = System.Enum.Parse(groupType, "Standalone");
                var group = sizesType.GetMethod("GetGroup", instanceFlags)
                    .Invoke(sizes, new[] { standalone });
                var fixedResolution = System.Enum.Parse(sizeKindType, "FixedResolution");
                var constructor = sizeType.GetConstructors(instanceFlags)
                    .Single(candidate => candidate.GetParameters().Length == 4);
                var size = constructor.Invoke(new object[]
                {
                    fixedResolution,
                    width,
                    height,
                    $"Task 9 {width}x{height}"
                });
                group.GetType().GetMethod("AddCustomSize", instanceFlags)
                    .Invoke(group, new[] { size });
                var customSizeIndex = (int)group.GetType()
                    .GetMethod("GetTotalCount", instanceFlags)
                    .Invoke(group, System.Array.Empty<object>()) - 1;

                var gameView = Resources.FindObjectsOfTypeAll(viewType).FirstOrDefault() ??
                               editorWindowType.GetMethod(
                                       "GetWindow",
                                       staticFlags,
                                       null,
                                       new[] { typeof(System.Type) },
                                       null)
                                   .Invoke(null, new object[] { viewType });
                var selectedSizeIndex = viewType.GetProperty("selectedSizeIndex", instanceFlags);
                var previousSizeIndex = (int)selectedSizeIndex.GetValue(gameView);
                selectedSizeIndex.SetValue(gameView, customSizeIndex);
                viewType.GetMethod("Repaint", instanceFlags)?.Invoke(gameView, System.Array.Empty<object>());
                return new GameViewSizeSelection(
                    group,
                    gameView,
                    selectedSizeIndex,
                    customSizeIndex,
                    previousSizeIndex);
            }

            public void Dispose()
            {
                const System.Reflection.BindingFlags instanceFlags =
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.NonPublic;
                selectedSizeIndex.SetValue(gameView, previousSizeIndex);
                group.GetType().GetMethod("RemoveCustomSize", instanceFlags)
                    .Invoke(group, new object[] { customSizeIndex });
            }
        }
    }
}
