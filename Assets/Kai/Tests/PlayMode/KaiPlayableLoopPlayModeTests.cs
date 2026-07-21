using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiPlayableLoopPlayModeTests
    {
        private const string SceneName = "KaiLakeDayGraybox";

        [UnityTest]
        public IEnumerator GeneratedSceneCompletesTheFullPlayableLoop()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var guide = SingleComponent<LandmarkGuide>();
            var director = SingleComponent<StoryDirector>();
            var presenter = SingleComponent<StoryBubblePresenter>();
            var badge = SingleComponent<BadgeScreen>();
            var player = SingleComponent<PlayerController>();
            var badgeContent = SingleObjectNamed("Badge Content");
            var readyView = Landmark("ready-to-go");
            var eyesView = Landmark("eyes-up");
            var helpView = Landmark("help-safely");
            var readyAnchor = LessonAnchor(readyView);
            var eyesAnchor = LessonAnchor(eyesView);
            var helpAnchor = LessonAnchor(helpView);

            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Waiting));

            Assert.That(guide.TryInteract("eyes-up", eyesAnchor), Is.False);
            Assert.That(player.ControlsEnabled, Is.False);
            presenter.ActivateAction();
            Assert.That(player.ControlsEnabled, Is.True);

            Assert.That(guide.TryInteract("ready-to-go", readyAnchor), Is.True);
            director.Submit("loose");
            presenter.ActivateAction();
            director.Submit("snug");
            presenter.ActivateAction();

            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Waiting));

            Assert.That(guide.TryInteract("eyes-up", eyesAnchor), Is.True);
            director.Submit("go-alone");
            presenter.ActivateAction();
            director.Submit("get-adult");
            presenter.ActivateAction();

            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Available));

            Assert.That(guide.TryInteract("help-safely", helpAnchor), Is.True);
            director.Submit("jump-in");
            presenter.ActivateAction();
            director.Submit("call-help");
            presenter.ActivateAction();
            director.Submit("swim-out");
            presenter.ActivateAction();
            director.Submit("throw-ring");
            presenter.ActivateAction();

            Assert.That(badgeContent.activeSelf, Is.True);
            Assert.That(player.ControlsEnabled, Is.False);
            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Complete));

            var completeChecks = ObjectsNamed("Complete Check");
            Assert.That(completeChecks, Has.Count.EqualTo(3));
            Assert.That(completeChecks, Has.All.Matches<GameObject>(check => check.activeSelf));

            badge.Dismiss();
            Assert.That(player.ControlsEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator GeneratedSceneCollidersKeepThePlayerInsideLandAndWorldBounds()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var player = SingleComponent<PlayerController>();
            var body = player.GetComponent<Rigidbody2D>();
            var shoreline = SingleObjectNamed("Shoreline").GetComponent<Collider2D>();
            player.enabled = false;

            body.position = new Vector2(-21f, 0f);
            body.linearVelocity = Vector2.left * 10f;
            yield return WaitForPhysicsSteps(10);

            Assert.That(body.position.x, Is.GreaterThan(-22f));

            body.position = new Vector2(13f, 0f);
            body.linearVelocity = Vector2.right * 10f;
            yield return WaitForPhysicsSteps(10);

            Assert.That(body.position.x, Is.LessThan(shoreline.bounds.min.x));
        }

        private static IEnumerator WaitForPhysicsSteps(int count)
        {
            for (var index = 0; index < count; index++)
            {
                yield return new WaitForFixedUpdate();
            }
        }

        private static T SingleComponent<T>() where T : Component
        {
            var components = SceneObjects()
                .Select(gameObject => gameObject.GetComponent<T>())
                .Where(component => component != null)
                .ToArray();
            Assert.That(components, Has.Length.EqualTo(1), $"Expected exactly one {typeof(T).Name} in the generated scene.");
            return components[0];
        }

        private static LandmarkView Landmark(string chapterId)
        {
            var landmark = SingleObjectNamed(chapterId);
            var view = landmark.GetComponent<LandmarkView>();
            Assert.That(view, Is.Not.Null, $"Expected {chapterId} to have a LandmarkView.");
            return view;
        }

        private static Transform LessonAnchor(LandmarkView view)
        {
            var anchor = view.transform.Find("Lesson Anchor");
            Assert.That(anchor, Is.Not.Null, $"Expected {view.ChapterId} to have a Lesson Anchor.");
            return anchor;
        }

        private static GameObject SingleObjectNamed(string name)
        {
            var objects = ObjectsNamed(name);
            Assert.That(objects, Has.Count.EqualTo(1), $"Expected exactly one scene object named {name}.");
            return objects[0];
        }

        private static System.Collections.Generic.List<GameObject> ObjectsNamed(string name) =>
            SceneObjects().Where(gameObject => gameObject.name == name).ToList();

        private static GameObject[] SceneObjects() =>
            SceneManager.GetActiveScene()
                .GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(transform => transform.gameObject)
                .ToArray();
    }
}
