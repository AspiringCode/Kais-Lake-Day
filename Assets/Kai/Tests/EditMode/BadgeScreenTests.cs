using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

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
                UnityEngine.Object.DestroyImmediate(createdObject);
            }
        }

        [Test]
        public void ShowRendersPersonalizedEndingAndLocksPlayerControls()
        {
            var screen = CreateGameObject("Badge").AddComponent<BadgeScreen>();
            var content = CreateGameObject("Badge Content");
            var playerObject = CreateGameObject("Player");
            playerObject.AddComponent<Rigidbody2D>();
            var player = playerObject.AddComponent<PlayerController>();
            var title = CreateText("Title");
            var summary = CreateText("Summary");
            var recap = CreateText("Recap");
            var ending = new CampaignEnding(
                EndingOutcome.PreparedProtector,
                EndingTheme.Prepared,
                "Prepared Protector",
                "Kai planned ahead and made choices that help everyone arrive ready.",
                new[]
                {
                    Record("jacket", "Wear a snug life jacket", "A snug life jacket helps keep you afloat."),
                    Record("help", "Call for adult help", "Calling first brings trained help.")
                });

            InvokeConfigure(screen, content, player, title, summary, recap);
            screen.Show(ending);

            Assert.That(content.activeSelf, Is.True);
            Assert.That(player.ControlsEnabled, Is.False);
            Assert.That(Text(title), Is.EqualTo("Prepared Protector"));
            Assert.That(Text(summary), Is.EqualTo("Kai planned ahead and made choices that help everyone arrive ready."));
            Assert.That(Text(recap), Is.EqualTo(
                "Kai's Lake Day\n- Wear a snug life jacket: A snug life jacket helps keep you afloat.\n" +
                "- Call for adult help: Calling first brings trained help."));
        }

        [Test]
        public void ConfigureRejectsEveryMissingRequiredReference()
        {
            var screen = CreateGameObject("Badge").AddComponent<BadgeScreen>();
            var content = CreateGameObject("Badge Content");
            var playerObject = CreateGameObject("Player");
            playerObject.AddComponent<Rigidbody2D>();
            var player = playerObject.AddComponent<PlayerController>();
            var title = CreateText("Title");
            var summary = CreateText("Summary");
            var recap = CreateText("Recap");
            var references = new object[] { content, player, title, summary, recap };

            for (var index = 0; index < references.Length; index++)
            {
                var missingReferences = (object[])references.Clone();
                missingReferences[index] = null;
                Assert.That(
                    () => InvokeConfigure(
                        screen,
                        (GameObject)missingReferences[0],
                        (PlayerController)missingReferences[1],
                        (Component)missingReferences[2],
                        (Component)missingReferences[3],
                        (Component)missingReferences[4]),
                    Throws.TypeOf<System.Reflection.TargetInvocationException>()
                        .With.InnerException.TypeOf<ArgumentNullException>(),
                    $"Reference at Configure position {index} should be required.");
            }
        }

        private GameObject CreateGameObject(string name)
        {
            var gameObject = new GameObject(name);
            createdObjects.Add(gameObject);
            return gameObject;
        }

        private Component CreateText(string name)
        {
            var gameObject = CreateGameObject(name);
            var textType = Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro", true);
            return gameObject.AddComponent(textType);
        }

        private static void InvokeConfigure(
            BadgeScreen screen,
            GameObject content,
            PlayerController player,
            Component title,
            Component summary,
            Component recap) =>
            screen.GetType()
                .GetMethod("Configure")
                ?.Invoke(screen, new object[] { content, player, title, summary, recap });

        private static string Text(Component component) =>
            (string)component.GetType().GetProperty("text")?.GetValue(component);

        private static SafeChoiceRecord Record(string id, string label, string feedback) =>
            new SafeChoiceRecord(
                "chapter",
                id,
                new StoryChoice(id, label, true, feedback, EndingTheme.Prepared));
    }
}
