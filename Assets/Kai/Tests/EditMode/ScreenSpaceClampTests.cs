using System;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class ScreenSpaceClampTests
    {
        [TestCase(900f, 500f, 740f, 420f)]
        [TestCase(-900f, -500f, -740f, -420f)]
        public void ClampKeepsBubbleInsideCanvas(float x, float y, float expectedX, float expectedY)
        {
            var result = ScreenSpaceClamp.Clamp(
                new Vector2(x, y),
                new Vector2(400f, 200f),
                new Vector2(1920f, 1080f),
                20f);

            Assert.That(result, Is.EqualTo(new Vector2(expectedX, expectedY)));
        }

        [Test]
        public void ClampCentersElementWhenItCannotFit()
        {
            var result = ScreenSpaceClamp.Clamp(
                new Vector2(100f, -100f),
                new Vector2(300f, 400f),
                new Vector2(200f, 200f),
                10f);

            Assert.That(result, Is.EqualTo(Vector2.zero));
        }

        [TestCase(-1f, 100f, 100f, 100f, 0f)]
        [TestCase(100f, -1f, 100f, 100f, 0f)]
        [TestCase(100f, 100f, -1f, 100f, 0f)]
        [TestCase(100f, 100f, 100f, -1f, 0f)]
        [TestCase(100f, 100f, 100f, 100f, -1f)]
        public void ClampRejectsNegativeSizesOrMargin(
            float elementWidth,
            float elementHeight,
            float containerWidth,
            float containerHeight,
            float margin)
        {
            Assert.That(
                () => ScreenSpaceClamp.Clamp(
                    Vector2.zero,
                    new Vector2(elementWidth, elementHeight),
                    new Vector2(containerWidth, containerHeight),
                    margin),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
