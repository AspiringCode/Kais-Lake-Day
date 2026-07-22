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
            asset.Configure("ready-to-go", "Ready", new[]
            {
                new StoryChapterAsset.BeatData("fit", "Choose", new[]
                {
                    new StoryChapterAsset.ChoiceData("snug", "Snug jacket", true, "Good.", EndingTheme.Prepared),
                    new StoryChapterAsset.ChoiceData("loose", "Loose jacket", false, "Try again.", EndingTheme.None)
                })
            });
            director.Configure(new[] { asset });

            var viewObject = new GameObject("View");
            var view = viewObject.AddComponent<LandmarkView>();
            var glow = new GameObject("Glow");
            var check = new GameObject("Check");
            view.Configure("ready-to-go", glow, check);
            var guideObject = new GameObject("Guide");
            var guide = guideObject.AddComponent<LandmarkGuide>();
            guide.Configure(director, new[] { "ready-to-go" }, new[] { view });

            var player = new GameObject("Player");
            player.AddComponent<Rigidbody2D>().gravityScale = 0f;
            player.AddComponent<BoxCollider2D>();
            player.AddComponent<PlayerController>();

            var zoneObject = new GameObject("Zone");
            var collider = zoneObject.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            var zone = zoneObject.AddComponent<InteractionZone>();
            var anchor = new GameObject("Anchor").transform;
            var prompt = new GameObject("Prompt");
            zone.Configure(guide, "ready-to-go", anchor, prompt);

            Assert.That(zone.TryInteract(), Is.False);
            Assert.That(prompt.activeSelf, Is.False);
            player.transform.position = zoneObject.transform.position;
            yield return new WaitForFixedUpdate();
            Assert.That(prompt.activeSelf, Is.True);
            Assert.That(zone.TryInteract(), Is.True);

            player.transform.position = Vector3.one * 10f;
            yield return new WaitForFixedUpdate();
            Assert.That(prompt.activeSelf, Is.False);

            Object.Destroy(player);
            Object.Destroy(zoneObject);
            Object.Destroy(directorObject);
            Object.Destroy(asset);
            Object.Destroy(viewObject);
            Object.Destroy(glow);
            Object.Destroy(check);
            Object.Destroy(guideObject);
            Object.Destroy(anchor.gameObject);
            Object.Destroy(prompt);
        }
    }
}
