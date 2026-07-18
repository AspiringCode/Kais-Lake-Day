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
    }
}
