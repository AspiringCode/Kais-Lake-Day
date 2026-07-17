using System;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class TopDownMotorTests
    {
        [Test]
        public void CardinalMovementUsesConfiguredSpeed()
        {
            Assert.That(TopDownMotor.CalculateVelocity(Vector2.right, 4f), Is.EqualTo(new Vector2(4f, 0f)));
        }

        [Test]
        public void DiagonalInputIsClamped()
        {
            Assert.That(TopDownMotor.CalculateVelocity(Vector2.one, 3f).magnitude, Is.EqualTo(3f).Within(0.001f));
        }

        [Test]
        public void ZeroInputStopsAndNegativeSpeedIsRejected()
        {
            Assert.That(TopDownMotor.CalculateVelocity(Vector2.zero, 3f), Is.EqualTo(Vector2.zero));
            Assert.Throws<ArgumentOutOfRangeException>(() => TopDownMotor.CalculateVelocity(Vector2.one, -1f));
        }
    }
}
