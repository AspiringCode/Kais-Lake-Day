using System;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

        public void Configure(Transform followTarget, Vector3 cameraOffset)
        {
            target = followTarget != null
                ? followTarget
                : throw new ArgumentNullException(nameof(followTarget));
            offset = cameraOffset;
            Refresh();
        }

        private void LateUpdate() => Refresh();

        public void Refresh()
        {
            if (target != null)
            {
                transform.position = CalculatePosition(target.position, offset);
            }
        }

        public static Vector3 CalculatePosition(Vector3 targetPosition, Vector3 cameraOffset) =>
            targetPosition + cameraOffset;
    }
}
