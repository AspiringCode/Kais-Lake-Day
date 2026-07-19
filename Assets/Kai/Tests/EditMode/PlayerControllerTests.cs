using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class PlayerControllerTests
    {
        [Test]
        public void DisabledControlsStopVelocityAndInteraction()
        {
            var player = new GameObject("Kai");
            var body = player.AddComponent<Rigidbody2D>();
            var controller = player.AddComponent<PlayerController>();
            var requests = 0;
            controller.InteractionRequested += () => requests++;
            body.linearVelocity = new Vector2(3f, 2f);

            controller.SetControlsEnabled(false);
            controller.RequestInteraction();

            Assert.That(controller.ControlsEnabled, Is.False);
            Assert.That(body.linearVelocity, Is.EqualTo(Vector2.zero));
            Assert.That(requests, Is.Zero);
            Object.DestroyImmediate(player);
        }

        [Test]
        public void ReenabledControlsPermitInteraction()
        {
            var player = new GameObject("Kai");
            player.AddComponent<Rigidbody2D>();
            var controller = player.AddComponent<PlayerController>();
            var requests = 0;
            controller.InteractionRequested += () => requests++;

            controller.SetControlsEnabled(false);
            controller.SetControlsEnabled(true);
            controller.RequestInteraction();

            Assert.That(controller.ControlsEnabled, Is.True);
            Assert.That(requests, Is.EqualTo(1));
            Object.DestroyImmediate(player);
        }
    }
}
