using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiSpriteAnimatorTests
    {
        [TestCase(0f, 1f, KaiFacing.Up)]
        [TestCase(0f, -1f, KaiFacing.Down)]
        [TestCase(-1f, 0f, KaiFacing.Left)]
        [TestCase(1f, 0f, KaiFacing.Right)]
        [TestCase(0.8f, 0.3f, KaiFacing.Right)]
        [TestCase(0.3f, -0.8f, KaiFacing.Down)]
        public void ResolveFacingUsesDominantAxis(float x, float y, KaiFacing expected)
        {
            Assert.That(KaiSpriteAnimator.ResolveFacing(new Vector2(x, y)), Is.EqualTo(expected));
        }

        [Test]
        public void RefreshWalksThenStopsOnTheCurrentDirectionsIdleFrame()
        {
            var gameObject = new GameObject("Kai animator test");
            var renderer = gameObject.AddComponent<SpriteRenderer>();
            var body = gameObject.AddComponent<Rigidbody2D>();
            var down = Frames();
            var up = Frames();
            var left = Frames();
            var right = Frames();
            try
            {
                var animator = gameObject.AddComponent<KaiSpriteAnimator>();
                animator.Configure(renderer, body, down, up, left, right, 6f);

                body.linearVelocity = Vector2.left;
                animator.Refresh(0f);
                Assert.That(animator.CurrentFacing, Is.EqualTo(KaiFacing.Left));
                Assert.That(animator.IsWalking, Is.True);
                Assert.That(renderer.sprite, Is.SameAs(left[1]));

                body.linearVelocity = Vector2.zero;
                animator.Refresh(1f);
                Assert.That(animator.CurrentFacing, Is.EqualTo(KaiFacing.Left));
                Assert.That(animator.IsWalking, Is.False);
                Assert.That(renderer.sprite, Is.SameAs(left[0]));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
                foreach (var sprite in down) Object.DestroyImmediate(sprite.texture);
                foreach (var sprite in up) Object.DestroyImmediate(sprite.texture);
                foreach (var sprite in left) Object.DestroyImmediate(sprite.texture);
                foreach (var sprite in right) Object.DestroyImmediate(sprite.texture);
            }
        }

        private static Sprite[] Frames()
        {
            var frames = new Sprite[3];
            for (var index = 0; index < frames.Length; index++)
            {
                var texture = new Texture2D(1, 1);
                texture.SetPixel(0, 0, Color.white);
                texture.Apply();
                frames[index] = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
            }
            return frames;
        }
    }
}
