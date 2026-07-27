using System;
using System.Linq;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class KaiSpriteAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Sprite[] down;
        [SerializeField] private Sprite[] up;
        [SerializeField] private Sprite[] left;
        [SerializeField] private Sprite[] right;
        [SerializeField, Min(1f)] private float framesPerSecond = 6f;
        private float elapsed;

        public KaiFacing CurrentFacing { get; private set; } = KaiFacing.Down;
        public bool IsWalking { get; private set; }

        public void Configure(
            SpriteRenderer spriteRenderer,
            Rigidbody2D rigidbody,
            Sprite[] downFrames,
            Sprite[] upFrames,
            Sprite[] leftFrames,
            Sprite[] rightFrames,
            float fps)
        {
            target = spriteRenderer != null
                ? spriteRenderer
                : throw new ArgumentNullException(nameof(spriteRenderer));
            body = rigidbody != null
                ? rigidbody
                : throw new ArgumentNullException(nameof(rigidbody));
            down = ValidateFrames(downFrames, nameof(downFrames));
            up = ValidateFrames(upFrames, nameof(upFrames));
            left = ValidateFrames(leftFrames, nameof(leftFrames));
            right = ValidateFrames(rightFrames, nameof(rightFrames));
            if (fps <= 0f) throw new ArgumentOutOfRangeException(nameof(fps));
            framesPerSecond = fps;
            elapsed = 0f;
            target.sprite = down[0];
        }

        public static KaiFacing ResolveFacing(Vector2 movement)
        {
            if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
                return movement.x < 0f ? KaiFacing.Left : KaiFacing.Right;
            return movement.y > 0f ? KaiFacing.Up : KaiFacing.Down;
        }

        public void Refresh(float deltaTime)
        {
            var velocity = body.linearVelocity;
            IsWalking = velocity.sqrMagnitude > 0.0001f;
            if (IsWalking) CurrentFacing = ResolveFacing(velocity);
            elapsed = IsWalking ? elapsed + Mathf.Max(0f, deltaTime) : 0f;
            var frames = Frames(CurrentFacing);
            var index = IsWalking ? 1 + Mathf.FloorToInt(elapsed * framesPerSecond) % 2 : 0;
            target.sprite = frames[index];
        }

        private void Update() => Refresh(Time.deltaTime);

        private Sprite[] Frames(KaiFacing facing) => facing switch
        {
            KaiFacing.Up => up,
            KaiFacing.Left => left,
            KaiFacing.Right => right,
            _ => down
        };

        private static Sprite[] ValidateFrames(Sprite[] frames, string name)
        {
            if (frames == null || frames.Length != 3 || frames.Any(frame => frame == null))
                throw new ArgumentException("Each direction requires three sprites.", name);
            return frames.ToArray();
        }
    }
}
