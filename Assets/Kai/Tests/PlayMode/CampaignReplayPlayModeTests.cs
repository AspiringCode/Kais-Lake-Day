using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace LakeSafe.Kai.Tests
{
    public sealed class CampaignReplayPlayModeTests
    {
        private const string SceneName = "KaiLakeDayGraybox";

        [UnityTest]
        public IEnumerator EpilogueReplayReloadsACompletelyFreshCampaign()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            CompleteCampaign();
            Assert.That(SceneObject("Badge Content").activeSelf, Is.True);

            var previousHandle = SceneManager.GetActiveScene().handle;
            SceneObject("Badge Content").transform.Find("Replay").GetComponent<Button>().onClick.Invoke();
            yield return new WaitUntil(() => SceneManager.GetActiveScene().handle != previousHandle);
            yield return null;

            Assert.That(SingleComponent<StoryDirector>().IsComplete("ready-to-go"), Is.False);
            Assert.That(Landmark("ready-to-go").Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(Landmark("eyes-up").Status, Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(Landmark("help-safely").Status, Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(
                Vector3.Distance(
                    SingleComponent<PlayerController>().transform.position,
                    new Vector3(-17f, -7f, 0f)),
                Is.LessThan(0.001f));
            Assert.That(SceneObject("Badge Content").activeSelf, Is.False);
        }

        private static void CompleteCampaign()
        {
            var guide = SingleComponent<LandmarkGuide>();
            var director = SingleComponent<StoryDirector>();
            var presenter = SingleComponent<StoryBubblePresenter>();

            CompleteLesson(guide, director, presenter, "ready-to-go", "snug", "check-conditions");
            CompleteLesson(guide, director, presenter, "eyes-up", "focused-watch", "confirm-ready");
            CompleteLesson(guide, director, presenter, "help-safely", "call-adult", "throw-ring");
        }

        private static void CompleteLesson(
            LandmarkGuide guide,
            StoryDirector director,
            StoryBubblePresenter presenter,
            string chapterId,
            string firstChoice,
            string secondChoice)
        {
            Assert.That(guide.TryInteract(chapterId, Landmark(chapterId).transform.Find("Lesson Anchor")), Is.True);
            director.Submit(firstChoice);
            presenter.ActivateAction();
            director.Submit(secondChoice);
            presenter.ActivateAction();
        }

        private static T SingleComponent<T>() where T : Component =>
            SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<T>(true))
                .Single();

        private static LandmarkView Landmark(string id) =>
            SceneObject(id).GetComponent<LandmarkView>();

        private static GameObject SceneObject(string name) =>
            SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(transform => transform.gameObject)
                .Single(gameObject => gameObject.name == name);
    }
}
