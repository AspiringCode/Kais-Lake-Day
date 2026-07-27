using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace LakeSafe.Kai.Tests
{
    public sealed class StoryBubblePresenterPlayModeTests
    {
        private readonly List<UnityEngine.Object> createdObjects = new List<UnityEngine.Object>();

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            for (var index = createdObjects.Count - 1; index >= 0; index--)
            {
                if (createdObjects[index] != null) UnityEngine.Object.Destroy(createdObjects[index]);
            }

            createdObjects.Clear();
            yield return null;
        }

        [UnityTest]
        public IEnumerator LessonChoicesFeedbackContinuationAndBadgeUseOneControlLock()
        {
            var fixture = CreateFixture(new[] { "ready-to-go" });
            var initialBubblePosition = new Vector2(-137f, -83f);
            fixture.Bubble.anchoredPosition = initialBubblePosition;
            fixture.Anchor.position = new Vector3(1000f, 1000f, 0f);

            Assert.That(fixture.Guide.TryInteract("ready-to-go", fixture.Anchor), Is.True);
            Canvas.ForceUpdateCanvases();
            yield return null;

            Assert.That(fixture.Bubble.gameObject.activeSelf, Is.True);
            Assert.That(fixture.Player.ControlsEnabled, Is.False);
            Assert.That(Text(fixture.Caption), Is.EqualTo("Which jacket fit is safest?"));
            Assert.That(fixture.ChoiceContainer.gameObject.activeSelf, Is.True);
            Assert.That(ActiveChildCount(fixture.ChoiceContainer), Is.EqualTo(2));
            AssertBubbleMovedAndClampedAtTopRight(fixture, initialBubblePosition);

            fixture.Director.Submit("loose");

            Assert.That(fixture.ChoiceContainer.gameObject.activeSelf, Is.False);
            Assert.That(fixture.ActionButton.gameObject.activeSelf, Is.True);
            Assert.That(Text(fixture.ActionLabel), Is.EqualTo("Try Again"));
            Assert.That(Text(fixture.Caption), Is.EqualTo("Choose a snug fit."));

            fixture.Presenter.ActivateAction();
            yield return null;

            Assert.That(fixture.ChoiceContainer.gameObject.activeSelf, Is.True);
            Assert.That(ActiveChildCount(fixture.ChoiceContainer), Is.EqualTo(2));
            Assert.That(fixture.ActionButton.gameObject.activeSelf, Is.False);
            Assert.That(Text(fixture.Caption), Is.EqualTo("Which jacket fit is safest?"));

            fixture.Director.Submit("snug");

            Assert.That(fixture.ChoiceContainer.gameObject.activeSelf, Is.False);
            Assert.That(Text(fixture.ActionLabel), Is.EqualTo("Continue"));

            fixture.Presenter.ActivateAction();

            Assert.That(fixture.Bubble.gameObject.activeSelf, Is.False);
            Assert.That(fixture.BadgeContent.activeSelf, Is.True);
            Assert.That(fixture.Player.ControlsEnabled, Is.False);
            Assert.That(Text(fixture.BadgeTitle), Is.EqualTo("Prepared Protector"));
            Assert.That(Text(fixture.BadgeLine), Is.EqualTo("Prepared line."));
            Assert.That(Text(fixture.BadgeRecap), Is.EqualTo("- Snug: Great fit."));

            fixture.Badge.Dismiss();

            Assert.That(fixture.BadgeContent.activeSelf, Is.False);
            Assert.That(fixture.Player.ControlsEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator ContinueAfterCorrectNonFinalBeatPresentsNextBeat()
        {
            var fixture = CreateFixture(new[] { "ready-to-go" });
            fixture.Director.Configure(new[]
            {
                CreateChapter(
                    "ready-to-go",
                    new StoryChapterAsset.BeatData("first", "First prompt", new[]
                    {
                        new StoryChapterAsset.ChoiceData("first-correct", "First correct", true, "Keep going.", EndingTheme.Prepared)
                    }),
                    new StoryChapterAsset.BeatData("second", "Second prompt", new[]
                    {
                        new StoryChapterAsset.ChoiceData("second-correct", "Second correct", true, "Finished.", EndingTheme.Prepared)
                    }))
            });

            Assert.That(fixture.Guide.TryInteract("ready-to-go", fixture.Anchor), Is.True);
            yield return null;

            fixture.Director.Submit("first-correct");

            Assert.That(Text(fixture.ActionLabel), Is.EqualTo("Continue"));
            Assert.That(fixture.ActionButton.gameObject.activeSelf, Is.True);

            fixture.Presenter.ActivateAction();
            yield return null;

            Assert.That(fixture.Bubble.gameObject.activeSelf, Is.True);
            Assert.That(fixture.Player.ControlsEnabled, Is.False);
            Assert.That(Text(fixture.Caption), Is.EqualTo("Second prompt"));
            Assert.That(fixture.ActionButton.gameObject.activeSelf, Is.False);
            Assert.That(fixture.ChoiceContainer.gameObject.activeSelf, Is.True);
            Assert.That(ActiveChildCount(fixture.ChoiceContainer), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ContinueAfterCompletedNonFinalChapterClosesBubbleAndClearsChoices()
        {
            var fixture = CreateFixture(new[] { "ready-to-go", "eyes-up" });
            fixture.Director.Configure(new[]
            {
                CreateChapter(
                    "ready-to-go",
                    new StoryChapterAsset.BeatData("ready", "Ready prompt", new[]
                    {
                        new StoryChapterAsset.ChoiceData("ready-correct", "Ready correct", true, "Ready complete.", EndingTheme.Prepared)
                    })),
                CreateChapter(
                    "eyes-up",
                    new StoryChapterAsset.BeatData("eyes", "Eyes prompt", new[]
                    {
                        new StoryChapterAsset.ChoiceData("eyes-correct", "Eyes correct", true, "Eyes complete.", EndingTheme.Prepared)
                    }))
            });

            Assert.That(fixture.Guide.TryInteract("ready-to-go", fixture.Anchor), Is.True);
            yield return null;
            Assert.That(ActiveChildCount(fixture.ChoiceContainer), Is.EqualTo(1));

            fixture.Director.Submit("ready-correct");
            fixture.Presenter.ActivateAction();
            yield return null;

            Assert.That(fixture.Bubble.gameObject.activeSelf, Is.False);
            Assert.That(fixture.Player.ControlsEnabled, Is.True);
            Assert.That(fixture.BadgeContent.activeSelf, Is.False);
            Assert.That(fixture.ChoiceContainer.childCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator PresenterReenableDoesNotDuplicateActionButtonHandling()
        {
            var fixture = CreateFixture(new[] { "ready-to-go" });
            Assert.That(fixture.Guide.TryInteract("ready-to-go", fixture.Anchor), Is.True);
            yield return null;
            fixture.Director.Submit("loose");

            fixture.Presenter.enabled = false;
            fixture.Presenter.enabled = true;
            fixture.Presenter.enabled = false;
            fixture.Presenter.enabled = true;
            var beatPresentations = 0;
            fixture.Director.BeatPresented += _ => beatPresentations++;

            fixture.ActionButton.onClick.Invoke();
            yield return null;

            Assert.That(beatPresentations, Is.EqualTo(1));
            Assert.That(Text(fixture.Caption), Is.EqualTo("Which jacket fit is safest?"));
            Assert.That(ActiveChildCount(fixture.ChoiceContainer), Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator WaitingLandmarkReminderDismissesThroughActionButton()
        {
            var fixture = CreateFixture(new[] { "ready-to-go", "eyes-up" });

            Assert.That(fixture.Guide.TryInteract("eyes-up", fixture.Anchor), Is.False);
            yield return null;

            Assert.That(fixture.Bubble.gameObject.activeSelf, Is.True);
            Assert.That(fixture.Player.ControlsEnabled, Is.False);
            Assert.That(Text(fixture.Caption), Is.EqualTo("Let's check our life jacket at the dock first."));
            Assert.That(fixture.ChoiceContainer.gameObject.activeSelf, Is.False);
            Assert.That(Text(fixture.ActionLabel), Is.EqualTo("Continue"));

            fixture.Presenter.ActivateAction();

            Assert.That(fixture.Bubble.gameObject.activeSelf, Is.False);
            Assert.That(fixture.Player.ControlsEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator ConfigureRejectsEveryMissingRequiredReference()
        {
            var fixture = CreateFixture(new[] { "ready-to-go" });
            var references = new object[]
            {
                fixture.Director,
                fixture.Guide,
                fixture.Player,
                fixture.Camera,
                fixture.Canvas,
                fixture.Bubble,
                fixture.Dialogue,
                fixture.Choices,
                fixture.ActionButton,
                fixture.ActionLabel,
                fixture.Badge
            };

            for (var index = 0; index < references.Length; index++)
            {
                var missingReferences = (object[])references.Clone();
                missingReferences[index] = null;
                Assert.That(
                    () => Invoke(fixture.Presenter, "Configure", missingReferences),
                    Throws.TypeOf<TargetInvocationException>()
                        .With.InnerException.TypeOf<ArgumentNullException>(),
                    $"Reference at Configure position {index} should be required.");
            }

            yield return null;
        }

        private Fixture CreateFixture(string[] chapterOrder)
        {
            var asset = CreateChapter(
                "ready-to-go",
                new StoryChapterAsset.BeatData("fit", "Which jacket fit is safest?", new[]
                {
                    new StoryChapterAsset.ChoiceData("snug", "Snug", true, "Great fit.", EndingTheme.Prepared),
                    new StoryChapterAsset.ChoiceData("loose", "Loose", false, "Choose a snug fit.", EndingTheme.None)
                }));

            var director = CreateGameObject("Director").AddComponent<StoryDirector>();
            director.Configure(new[] { asset });
            var guide = CreateGameObject("Guide").AddComponent<LandmarkGuide>();
            guide.Configure(director, chapterOrder, Array.Empty<LandmarkView>());

            var playerObject = CreateGameObject("Player");
            playerObject.AddComponent<Rigidbody2D>().gravityScale = 0f;
            var player = playerObject.AddComponent<PlayerController>();

            var camera = CreateGameObject("Camera").AddComponent<Camera>();
            camera.orthographic = true;
            camera.transform.position = new Vector3(0f, 0f, -10f);

            var canvasObject = CreateRectGameObject("Canvas");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var bubbleObject = CreateRectGameObject("Bubble");
            var bubble = bubbleObject.GetComponent<RectTransform>();
            bubble.SetParent(canvasObject.transform, false);
            bubble.sizeDelta = new Vector2(400f, 200f);
            bubbleObject.SetActive(false);

            var caption = CreateText(bubble, "Caption");
            var dialogue = CreateGameObject("Dialogue").AddComponent<DialoguePanel>();
            dialogue.transform.SetParent(bubble, false);
            Invoke(dialogue, "Configure", director, caption, null);

            var choiceObject = CreateGameObject("Choices");
            choiceObject.transform.SetParent(bubble, false);
            var choices = choiceObject.AddComponent<ChoicePanel>();
            var choiceContainer = CreateGameObject("Choice Container").transform;
            choiceContainer.SetParent(choiceObject.transform, false);
            var choicePrefab = CreateButton("Choice Prefab", out _);
            choicePrefab.gameObject.SetActive(false);
            choices.Configure(director, choicePrefab, choiceContainer);

            var actionButton = CreateButton("Action", out var actionLabel);
            actionButton.transform.SetParent(bubble, false);
            actionButton.gameObject.SetActive(false);

            var badgeObject = CreateGameObject("Badge");
            var badge = badgeObject.AddComponent<BadgeScreen>();
            var badgeContent = CreateRectGameObject("Badge Content");
            badgeContent.AddComponent<CanvasGroup>();
            badgeContent.transform.SetParent(canvasObject.transform, false);
            var badgeTitle = CreateText(badgeContent.transform, "Badge Title");
            var badgeNameplate = CreateText(badgeContent.transform, "Badge Nameplate");
            var badgeLine = CreateText(badgeContent.transform, "Badge Line");
            var badgeHero = CreateRectGameObject("Badge Hero").AddComponent<Image>();
            badgeHero.transform.SetParent(badgeContent.transform, false);
            var badgeRecapPanel = CreateGameObject("Badge Recap Panel");
            badgeRecapPanel.transform.SetParent(badgeContent.transform, false);
            var badgeRecap = CreateText(badgeContent.transform, "Badge Recap");
            var badgeRecapToggleLabel = CreateText(badgeContent.transform, "Badge Recap Toggle Label");
            var badgeFade = badgeContent.AddComponent(
                Type.GetType("LakeSafe.Kai.CanvasGroupFade, LakeSafe.Kai.Runtime", true));
            Invoke(
                badge,
                "Configure",
                badgeContent,
                player,
                CreateEndingCatalog(),
                badgeHero,
                badgeTitle,
                badgeNameplate,
                badgeLine,
                badgeRecapPanel,
                badgeRecap,
                badgeRecapToggleLabel,
                badgeFade);

            var presenterObject = CreateGameObject("Presenter");
            presenterObject.SetActive(false);
            var presenter = presenterObject.AddComponent<StoryBubblePresenter>();
            Invoke(
                presenter,
                "Configure",
                director,
                guide,
                player,
                camera,
                canvas,
                bubble,
                dialogue,
                choices,
                actionButton,
                actionLabel,
                badge);
            presenterObject.SetActive(true);

            var anchor = CreateGameObject("Anchor").transform;
            Canvas.ForceUpdateCanvases();
            return new Fixture(
                director,
                guide,
                player,
                camera,
                canvas,
                bubble,
                caption,
                dialogue,
                choices,
                choiceContainer,
                actionButton,
                actionLabel,
                badge,
                badgeContent,
                badgeTitle,
                badgeLine,
                badgeRecap,
                presenter,
                anchor);
        }

        private StoryChapterAsset CreateChapter(
            string chapterId,
            params StoryChapterAsset.BeatData[] beats)
        {
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            createdObjects.Add(asset);
            asset.Configure(chapterId, chapterId, beats);
            return asset;
        }

        private EndingPresentationCatalog CreateEndingCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<EndingPresentationCatalog>();
            createdObjects.Add(catalog);
            catalog.Configure(new[]
            {
                EndingEntry(EndingOutcome.PreparedProtector, "Prepared Protector", "Prepared line."),
                EndingEntry(EndingOutcome.ThoughtfulLakeSteward, "Thoughtful Lake Steward", "Steward line."),
                EndingEntry(EndingOutcome.HelpfulTrailGuide, "Helpful Trail Guide", "Guide line."),
                EndingEntry(EndingOutcome.LakeSafeChampion, "LakeSafe Champion", "Champion line.")
            });
            return catalog;
        }

        private EndingPresentationCatalog.Entry EndingEntry(
            EndingOutcome outcome,
            string title,
            string line) =>
            new EndingPresentationCatalog.Entry(
                outcome,
                CreateSprite(title),
                title,
                line,
                $"{title} description.",
                Color.cyan);

        private Sprite CreateSprite(string name)
        {
            var texture = new Texture2D(1, 1) { name = $"{name} Texture" };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            var sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
            sprite.name = name;
            createdObjects.Add(sprite);
            createdObjects.Add(texture);
            return sprite;
        }

        private Button CreateButton(string name, out Component label)
        {
            var buttonObject = CreateRectGameObject(name);
            var button = buttonObject.AddComponent<Button>();
            label = CreateText(buttonObject.transform, "Label");
            return button;
        }

        private Component CreateText(Transform parent, string name)
        {
            var textType = Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro", true);
            var textObject = CreateRectGameObject(name);
            textObject.transform.SetParent(parent, false);
            return textObject.AddComponent(textType);
        }

        private GameObject CreateGameObject(string name)
        {
            var gameObject = new GameObject(name);
            createdObjects.Add(gameObject);
            return gameObject;
        }

        private GameObject CreateRectGameObject(string name)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            createdObjects.Add(gameObject);
            return gameObject;
        }

        private static void Invoke(object target, string methodName, params object[] arguments)
        {
            target.GetType()
                .GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public)
                ?.Invoke(target, arguments);
        }

        private static string Text(Component component) =>
            (string)component.GetType().GetProperty("text")?.GetValue(component);

        private static int ActiveChildCount(Transform parent) =>
            parent.Cast<Transform>().Count(child => child.gameObject.activeSelf);

        private static void AssertBubbleMovedAndClampedAtTopRight(
            Fixture fixture,
            Vector2 initialPosition)
        {
            var canvasRect = (RectTransform)fixture.Canvas.transform;
            var horizontalLimit = Mathf.Max(0f, (canvasRect.rect.width - fixture.Bubble.rect.width) * 0.5f - 20f);
            var verticalLimit = Mathf.Max(0f, (canvasRect.rect.height - fixture.Bubble.rect.height) * 0.5f - 20f);
            Assert.That(fixture.Bubble.anchoredPosition, Is.Not.EqualTo(initialPosition));
            Assert.That(fixture.Bubble.anchoredPosition.x, Is.EqualTo(horizontalLimit).Within(0.01f));
            Assert.That(fixture.Bubble.anchoredPosition.y, Is.EqualTo(verticalLimit).Within(0.01f));
        }

        private sealed class Fixture
        {
            public Fixture(
                StoryDirector director,
                LandmarkGuide guide,
                PlayerController player,
                Camera camera,
                Canvas canvas,
                RectTransform bubble,
                Component caption,
                DialoguePanel dialogue,
                ChoicePanel choices,
                Transform choiceContainer,
                Button actionButton,
                Component actionLabel,
                BadgeScreen badge,
                GameObject badgeContent,
                Component badgeTitle,
                Component badgeLine,
                Component badgeRecap,
                StoryBubblePresenter presenter,
                Transform anchor)
            {
                Director = director;
                Guide = guide;
                Player = player;
                Camera = camera;
                Canvas = canvas;
                Bubble = bubble;
                Caption = caption;
                Dialogue = dialogue;
                Choices = choices;
                ChoiceContainer = choiceContainer;
                ActionButton = actionButton;
                ActionLabel = actionLabel;
                Badge = badge;
                BadgeContent = badgeContent;
                BadgeTitle = badgeTitle;
                BadgeLine = badgeLine;
                BadgeRecap = badgeRecap;
                Presenter = presenter;
                Anchor = anchor;
            }

            public StoryDirector Director { get; }
            public LandmarkGuide Guide { get; }
            public PlayerController Player { get; }
            public Camera Camera { get; }
            public Canvas Canvas { get; }
            public RectTransform Bubble { get; }
            public Component Caption { get; }
            public DialoguePanel Dialogue { get; }
            public ChoicePanel Choices { get; }
            public Transform ChoiceContainer { get; }
            public Button ActionButton { get; }
            public Component ActionLabel { get; }
            public BadgeScreen Badge { get; }
            public GameObject BadgeContent { get; }
            public Component BadgeTitle { get; }
            public Component BadgeLine { get; }
            public Component BadgeRecap { get; }
            public StoryBubblePresenter Presenter { get; }
            public Transform Anchor { get; }
        }
    }
}
