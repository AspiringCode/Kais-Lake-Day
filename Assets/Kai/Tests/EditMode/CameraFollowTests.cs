using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class CameraFollowTests
    {
        [Test]
        public void CalculatePositionTracksTargetAndPreservesCameraOffset()
        {
            var result = CameraFollow.CalculatePosition(new Vector3(6f, -2f, 0f), new Vector3(0f, 0f, -10f));

            Assert.That(result, Is.EqualTo(new Vector3(6f, -2f, -10f)));
        }

        [Test]
        public void RefreshMovesCameraAfterTargetMoves()
        {
            var cameraObject = new GameObject("Camera");
            var targetObject = new GameObject("Kai");
            var follow = cameraObject.AddComponent<CameraFollow>();
            follow.Configure(targetObject.transform, new Vector3(0f, 0f, -10f));
            targetObject.transform.position = new Vector3(3f, 4f, 0f);

            follow.Refresh();

            Assert.That(cameraObject.transform.position, Is.EqualTo(new Vector3(3f, 4f, -10f)));
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(targetObject);
        }

        [Test]
        public void CalculatePositionClampsViewportInsideWorldBounds()
        {
            var result = CameraFollow.CalculatePosition(
                new Vector3(100f, -100f, 0f), new Vector3(0f, 0f, -10f),
                new Rect(-22f, -14f, 44f, 28f), 6f, 16f / 9f);

            Assert.That(result.x, Is.EqualTo(22f - 6f * 16f / 9f).Within(0.001f));
            Assert.That(result.y, Is.EqualTo(-8f).Within(0.001f));
            Assert.That(result.z, Is.EqualTo(-10f));
        }

        [Test]
        public void CalculatePositionCentersAxisWhenViewportIsLargerThanBounds()
        {
            var result = CameraFollow.CalculatePosition(
                new Vector3(10f, 10f, 0f), new Vector3(0f, 0f, -10f),
                new Rect(-4f, -3f, 8f, 6f), 6f, 2f);

            Assert.That(result.x, Is.EqualTo(0f));
            Assert.That(result.y, Is.EqualTo(0f));
        }
    }
}
