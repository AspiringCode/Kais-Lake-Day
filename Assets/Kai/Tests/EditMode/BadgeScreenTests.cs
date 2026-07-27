using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace LakeSafe.Kai.Tests
{
    public sealed class BadgeScreenTests
    {
        private readonly List<UnityEngine.Object> createdObjects = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var createdObject in createdObjects)
            {
                if (createdObject != null) UnityEngine.Object.DestroyImmediate(createdObject);
            }
        }

        [TestCase(EndingOutcome.PreparedProtector, "Prepared Protector")]
        [TestCase(EndingOutcome.ThoughtfulLakeSteward, "Thoughtful Lake Steward")]
        [TestCase(EndingOutcome.HelpfulTrailGuide, "Helpful Trail Guide")]
        [TestCase(EndingOutcome.LakeSafeChampion, "LakeSafe Champion")]
        public void ShowSelectsIllustratedPresentationAndLocksPlayerControls(
            EndingOutcome outcome,
            string expectedTitle)
        {
            var fixture = CreateFixture();
            var presentation = fixture.Catalog.Get(outcome);
            var ending = Ending(
                outcome,
                Record("jacket", "Wear a snug life jacket", "A snug life jacket helps keep you afloat."),
                Record("help", "Call for adult help", "Calling first brings trained help."));

            fixture.Screen.Show(ending);

            Assert.That(fixture.Content.activeSelf, Is.True);
            Assert.That(fixture.Player.ControlsEnabled, Is.False);
            Assert.That(CurrentPresentation(fixture.Screen).Outcome, Is.EqualTo(outcome));
            Assert.That(fixture.Hero.sprite, Is.SameAs(presentation.Hero));
            Assert.That(Text(fixture.Title), Is.EqualTo(expectedTitle));
            Assert.That(Text(fixture.Nameplate), Is.EqualTo("KAI"));
            Assert.That(Text(fixture.Line), Is.EqualTo(presentation.Line));
            Assert.That(Property<Color>(fixture.Title, "color"), Is.EqualTo(presentation.Accent));
            Assert.That(fixture.RecapPanel.activeSelf, Is.False);
            Assert.That(Text(fixture.RecapToggleLabel), Is.EqualTo("What Kai learned"));
        }

        [Test]
        public void ToggleRecapExpandsOrderedSafeChoicesAndUpdatesItsLabel()
        {
            var fixture = CreateFixture();
            fixture.Screen.Show(Ending(
                EndingOutcome.PreparedProtector,
                Record("jacket", "Wear a snug life jacket", "A snug life jacket helps keep you afloat."),
                Record("help", "Call for adult help", "Calling first brings trained help.")));

            Invoke(fixture.Screen, "ToggleRecap");

            Assert.That(fixture.RecapPanel.activeSelf, Is.True);
            Assert.That(Text(fixture.RecapToggleLabel), Is.EqualTo("Hide what Kai learned"));
            Assert.That(Text(fixture.Recap), Is.EqualTo(
                "- Wear a snug life jacket: A snug life jacket helps keep you afloat.\n" +
                "- Call for adult help: Calling first brings trained help."));

            Invoke(fixture.Screen, "ToggleRecap");

            Assert.That(fixture.RecapPanel.activeSelf, Is.False);
            Assert.That(Text(fixture.RecapToggleLabel), Is.EqualTo("What Kai learned"));
        }

        [Test]
        public void DismissCollapsesRecapAndRestoresPlayerControls()
        {
            var fixture = CreateFixture();
            fixture.Screen.Show(Ending(
                EndingOutcome.PreparedProtector,
                Record("jacket", "Wear a snug life jacket", "Ready.")));
            Invoke(fixture.Screen, "ToggleRecap");

            fixture.Screen.Dismiss();

            Assert.That(fixture.Content.activeSelf, Is.False);
            Assert.That(fixture.RecapPanel.activeSelf, Is.False);
            Assert.That(Text(fixture.RecapToggleLabel), Is.EqualTo("What Kai learned"));
            Assert.That(fixture.Player.ControlsEnabled, Is.True);
        }

        [Test]
        public void ConfigureRejectsEveryMissingRequiredReference()
        {
            var fixture = CreateFixture(configure: false);
            var references = new object[]
            {
                fixture.Content,
                fixture.Player,
                fixture.Catalog,
                fixture.Hero,
                fixture.Title,
                fixture.Nameplate,
                fixture.Line,
                fixture.RecapPanel,
                fixture.Recap,
                fixture.RecapToggleLabel,
                fixture.Fade
            };

            for (var index = 0; index < references.Length; index++)
            {
                var missingReferences = (object[])references.Clone();
                missingReferences[index] = null;
                Assert.That(
                    () => InvokeConfigure(fixture.Screen, missingReferences),
                    Throws.TypeOf<TargetInvocationException>()
                        .With.InnerException.TypeOf<ArgumentNullException>(),
                    $"Reference at Configure position {index} should be required.");
            }
        }

        private Fixture CreateFixture(bool configure = true)
        {
            var screen = CreateGameObject("Badge").AddComponent<BadgeScreen>();
            var content = CreateGameObject(
                "Badge Content",
                typeof(RectTransform),
                typeof(CanvasGroup));
            var playerObject = CreateGameObject("Player", typeof(Rigidbody2D));
            var player = playerObject.AddComponent<PlayerController>();
            var catalog = CreateCatalog();
            var hero = CreateGameObject("Hero", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            var title = CreateText("Title");
            var nameplate = CreateText("Nameplate");
            var line = CreateText("Line");
            var recapPanel = CreateGameObject("Recap Panel");
            var recap = CreateText("Recap");
            var recapToggleLabel = CreateText("Recap Toggle Label");
            var fade = content.AddComponent(
                Type.GetType("LakeSafe.Kai.CanvasGroupFade, LakeSafe.Kai.Runtime", true));

            var fixture = new Fixture(
                screen,
                content,
                player,
                catalog,
                hero,
                title,
                nameplate,
                line,
                recapPanel,
                recap,
                recapToggleLabel,
                fade);
            if (configure)
            {
                InvokeConfigure(screen, fixture.ConfigureReferences);
            }

            return fixture;
        }

        private EndingPresentationCatalog CreateCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<EndingPresentationCatalog>();
            createdObjects.Add(catalog);
            catalog.Configure(new[]
            {
                Entry(EndingOutcome.PreparedProtector, "Prepared Protector", new Color32(246, 161, 58, 255)),
                Entry(EndingOutcome.ThoughtfulLakeSteward, "Thoughtful Lake Steward", new Color32(78, 197, 165, 255)),
                Entry(EndingOutcome.HelpfulTrailGuide, "Helpful Trail Guide", new Color32(77, 142, 232, 255)),
                Entry(EndingOutcome.LakeSafeChampion, "LakeSafe Champion", new Color32(242, 201, 76, 255))
            });
            return catalog;
        }

        private EndingPresentationCatalog.Entry Entry(
            EndingOutcome outcome,
            string title,
            Color accent) =>
            new EndingPresentationCatalog.Entry(
                outcome,
                CreateSprite(title),
                title,
                $"{title} line",
                $"{title} description",
                accent);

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

        private GameObject CreateGameObject(string name, params Type[] components)
        {
            var gameObject = new GameObject(name, components);
            createdObjects.Add(gameObject);
            return gameObject;
        }

        private Component CreateText(string name)
        {
            var textType = Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro", true);
            return CreateGameObject(name, typeof(RectTransform)).AddComponent(textType);
        }

        private static void InvokeConfigure(BadgeScreen screen, object[] references)
        {
            var configure = screen.GetType()
                .GetMethods()
                .SingleOrDefault(method => method.Name == "Configure" &&
                                           method.GetParameters().Length == references.Length);
            configure?.Invoke(screen, references);
        }

        private static void Invoke(BadgeScreen screen, string methodName) =>
            screen.GetType().GetMethod(methodName)?.Invoke(screen, Array.Empty<object>());

        private static EndingPresentationCatalog.Entry CurrentPresentation(BadgeScreen screen) =>
            (EndingPresentationCatalog.Entry)screen.GetType()
                .GetProperty("CurrentPresentation")
                ?.GetValue(screen);

        private static string Text(Component component) =>
            Property<string>(component, "text");

        private static T Property<T>(Component component, string propertyName) =>
            (T)component.GetType().GetProperty(propertyName)?.GetValue(component);

        private static CampaignEnding Ending(
            EndingOutcome outcome,
            params SafeChoiceRecord[] records) =>
            new CampaignEnding(outcome, EndingTheme.Prepared, "Legacy title", "Legacy summary", records);

        private static SafeChoiceRecord Record(string id, string label, string feedback) =>
            new SafeChoiceRecord(
                "chapter",
                id,
                new StoryChoice(id, label, true, feedback, EndingTheme.Prepared));

        private sealed class Fixture
        {
            public Fixture(
                BadgeScreen screen,
                GameObject content,
                PlayerController player,
                EndingPresentationCatalog catalog,
                Image hero,
                Component title,
                Component nameplate,
                Component line,
                GameObject recapPanel,
                Component recap,
                Component recapToggleLabel,
                Component fade)
            {
                Screen = screen;
                Content = content;
                Player = player;
                Catalog = catalog;
                Hero = hero;
                Title = title;
                Nameplate = nameplate;
                Line = line;
                RecapPanel = recapPanel;
                Recap = recap;
                RecapToggleLabel = recapToggleLabel;
                Fade = fade;
            }

            public BadgeScreen Screen { get; }
            public GameObject Content { get; }
            public PlayerController Player { get; }
            public EndingPresentationCatalog Catalog { get; }
            public Image Hero { get; }
            public Component Title { get; }
            public Component Nameplate { get; }
            public Component Line { get; }
            public GameObject RecapPanel { get; }
            public Component Recap { get; }
            public Component RecapToggleLabel { get; }
            public Component Fade { get; }
            public object[] ConfigureReferences => new object[]
            {
                Content,
                Player,
                Catalog,
                Hero,
                Title,
                Nameplate,
                Line,
                RecapPanel,
                Recap,
                RecapToggleLabel,
                Fade
            };
        }
    }
}
