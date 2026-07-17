using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace LakeSafe.Kai.Tests
{
    public sealed class InteractionZonePlayModeTests
    {
        [UnityTest]
        public IEnumerator InteractionOnlyWorksWhilePlayerIsInside()
        {
            var directorObject = new GameObject("Director");
            var director = directorObject.AddComponent<StoryDirector>();
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            asset.Configure("ready", "Ready", new[]
            {
                new StoryChapterAsset.BeatData("fit", "Choose", new[]
                {
                    new StoryChapterAsset.ChoiceData("snug", "Snug jacket", true, "Good."),
                    new StoryChapterAsset.ChoiceData("loose", "Loose jacket", false, "Try again.")
                })
            });
            director.Configure(new[] { asset });

            var player = new GameObject("Player");
            player.AddComponent<Rigidbody2D>().gravityScale = 0f;
            player.AddComponent<BoxCollider2D>();
            player.AddComponent<PlayerController>();

            var zoneObject = new GameObject("Zone");
            var collider = zoneObject.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            var zone = zoneObject.AddComponent<InteractionZone>();
            zone.Configure(director, "ready");

            Assert.That(zone.TryInteract(), Is.False);
            player.transform.position = zoneObject.transform.position;
            yield return new WaitForFixedUpdate();
            Assert.That(zone.TryInteract(), Is.True);

            Object.Destroy(player);
            Object.Destroy(zoneObject);
            Object.Destroy(directorObject);
            Object.Destroy(asset);
        }
    }
}
