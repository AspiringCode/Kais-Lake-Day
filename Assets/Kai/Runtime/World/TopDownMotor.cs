using System;
using UnityEngine;

namespace LakeSafe.Kai
{
    public static class TopDownMotor
    {
        public static Vector2 CalculateVelocity(Vector2 input, float speed)
        {
            if (speed < 0f) throw new ArgumentOutOfRangeException(nameof(speed));
            return Vector2.ClampMagnitude(input, 1f) * speed;
        }
    }
}
