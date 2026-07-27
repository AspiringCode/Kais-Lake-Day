using System;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
        [SerializeField] private Rect worldBounds;
        [SerializeField] private bool useBounds;
        private Camera cameraComponent;

        public bool UsesBounds => useBounds;
        public Rect WorldBounds => worldBounds;

        private void Awake() => ConfigureCameraSorting();

        public void Configure(Transform followTarget, Vector3 cameraOffset)
        {
            target = followTarget != null
                ? followTarget
                : throw new ArgumentNullException(nameof(followTarget));
            offset = cameraOffset;
            useBounds = false;
            Refresh();
        }

        public void Configure(Transform followTarget, Vector3 cameraOffset, Rect bounds)
        {
            target = followTarget != null
                ? followTarget
                : throw new ArgumentNullException(nameof(followTarget));
            offset = cameraOffset;
            worldBounds = bounds;
            useBounds = true;
            cameraComponent = GetComponent<Camera>();
            Refresh();
        }

        private void LateUpdate() => Refresh();

        public void Refresh()
        {
            ConfigureCameraSorting();

            if (target != null)
            {
                transform.position = useBounds && cameraComponent != null
                    ? CalculatePosition(target.position, offset, worldBounds, cameraComponent.orthographicSize, cameraComponent.aspect)
                    : CalculatePosition(target.position, offset);
            }
        }

        private void ConfigureCameraSorting()
        {
            if (cameraComponent == null)
            {
                cameraComponent = GetComponent<Camera>();
            }

            if (cameraComponent != null)
            {
                cameraComponent.transparencySortMode = TransparencySortMode.CustomAxis;
                cameraComponent.transparencySortAxis = Vector3.up;
            }
        }

        public static Vector3 CalculatePosition(Vector3 targetPosition, Vector3 cameraOffset) =>
            targetPosition + cameraOffset;

        public static Vector3 CalculatePosition(Vector3 targetPosition, Vector3 cameraOffset, Rect bounds, float orthographicSize, float aspect)
        {
            var desired = targetPosition + cameraOffset;
            var halfWidth = orthographicSize * aspect;
            desired.x = ClampAxis(desired.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth, bounds.center.x);
            desired.y = ClampAxis(desired.y, bounds.yMin + orthographicSize, bounds.yMax - orthographicSize, bounds.center.y);
            return desired;
        }

        private static float ClampAxis(float value, float minimum, float maximum, float center) =>
            minimum > maximum ? center : Mathf.Clamp(value, minimum, maximum);
    }
}
