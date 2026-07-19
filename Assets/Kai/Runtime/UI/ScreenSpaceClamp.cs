using System;
using UnityEngine;

namespace LakeSafe.Kai
{
    public static class ScreenSpaceClamp
    {
        public static Vector2 Clamp(
            Vector2 desiredCenter,
            Vector2 elementSize,
            Vector2 containerSize,
            float margin)
        {
            ValidateNonNegative(elementSize.x, nameof(elementSize));
            ValidateNonNegative(elementSize.y, nameof(elementSize));
            ValidateNonNegative(containerSize.x, nameof(containerSize));
            ValidateNonNegative(containerSize.y, nameof(containerSize));
            ValidateNonNegative(margin, nameof(margin));

            return new Vector2(
                ClampAxis(desiredCenter.x, elementSize.x, containerSize.x, margin),
                ClampAxis(desiredCenter.y, elementSize.y, containerSize.y, margin));
        }

        private static float ClampAxis(float desired, float elementSize, float containerSize, float margin)
        {
            var limit = (containerSize - elementSize) * 0.5f - margin;
            return limit < 0f ? 0f : Mathf.Clamp(desired, -limit, limit);
        }

        private static void ValidateNonNegative(float value, string parameterName)
        {
            if (value < 0f) throw new ArgumentOutOfRangeException(parameterName);
        }
    }
}
