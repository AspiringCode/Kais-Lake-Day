using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiPlayableLoopPlayModeTests
    {
        private const string SceneName = "KaiLakeDayGraybox";
        private static readonly string[] ObstacleSolidPaths =
        {
            "World/Colliders/Tree West/Solid Collider",
            "World/Colliders/Rock Center/Solid Collider",
            "World/Landmarks/ready-to-go/Solid Collider"
        };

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
            var recap = SingleObjectNamed("Recap");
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
            director.Submit("check-conditions");
            presenter.ActivateAction();

            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Waiting));

            Assert.That(guide.TryInteract("eyes-up", eyesAnchor), Is.True);
            director.Submit("focused-watch");
            presenter.ActivateAction();
            director.Submit("confirm-ready");
            presenter.ActivateAction();

            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Available));

            Assert.That(guide.TryInteract("help-safely", helpAnchor), Is.True);
            director.Submit("call-adult");
            presenter.ActivateAction();
            director.Submit("throw-ring");
            presenter.ActivateAction();

            Assert.That(badgeContent.activeSelf, Is.True);
            Assert.That(player.ControlsEnabled, Is.False);
            Assert.That(readyView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(eyesView.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(helpView.Status, Is.EqualTo(LandmarkStatus.Complete));

            var ending = director.ResolveEnding();
            Assert.That(ending.Choices.Select(choice => choice.ChoiceId), Is.EqualTo(new[]
            {
                "snug", "check-conditions", "focused-watch", "confirm-ready", "call-adult", "throw-ring"
            }));
            Assert.That(ending.Choices, Has.Count.EqualTo(6));
            Assert.That(ending.Choices.Any(choice => choice.ChoiceId == "loose"), Is.False);
            Assert.That(ending.Title, Is.EqualTo("Prepared Protector"));
            Assert.That(ending.Choices.Count(choice => choice.EndingTheme == EndingTheme.Prepared), Is.EqualTo(3));
            Assert.That(ending.Choices.Count(choice => choice.EndingTheme == EndingTheme.Steward), Is.EqualTo(2));
            Assert.That(ending.Choices.Count(choice => choice.EndingTheme == EndingTheme.Guide), Is.EqualTo(1));
            AssertRecapOrder(
                Text(recap),
                "Put on and fasten the snug life jacket",
                "Check the weather, water, and shoreline",
                "Keep the watcher focused on swimmers and conditions",
                "Wait for the next watcher to confirm they are ready",
                "Call loudly for a trusted adult and point out the emergency",
                "Throw a flotation ring from a stable spot");
            Assert.That(Text(recap), Does.Not.Contain("Wear it loose and leave the straps open"));

            var completeChecks = ObjectsNamed("Complete Check");
            Assert.That(completeChecks, Has.Count.EqualTo(3));
            Assert.That(completeChecks, Has.All.Matches<GameObject>(check => check.activeSelf));

            badge.Dismiss();
            Assert.That(player.ControlsEnabled, Is.True);
        }

        [UnityTest]
        public IEnumerator GeneratedSceneThreeChoiceLessonKeepsChoicesInsideBubbleAndClearOfReplay()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var guide = SingleComponent<LandmarkGuide>();
            var bubble = GameObject.Find("UI").transform.Find("Story Bubble").GetComponent<RectTransform>();
            var replay = bubble.Find("Replay Button").GetComponent<RectTransform>();
            var action = bubble.Find("Action Button").GetComponent<RectTransform>();

            Assert.That(guide.TryInteract("ready-to-go", LessonAnchor(Landmark("ready-to-go"))), Is.True);
            Canvas.ForceUpdateCanvases();
            yield return null;
            Canvas.ForceUpdateCanvases();

            var choices = bubble.Find("Choices").GetComponentsInChildren<Button>(false);
            Assert.That(choices, Has.Length.EqualTo(3));
            foreach (var choice in choices)
            {
                var choiceRect = choice.GetComponent<RectTransform>();
                Assert.That(IsInside(choiceRect, bubble), Is.True, $"{choice.name} must remain inside the Story Bubble.");
                Assert.That(Overlaps(choiceRect, replay), Is.False, $"{choice.name} must not overlap Replay.");
                Assert.That(Overlaps(choiceRect, action), Is.False, $"{choice.name} must not overlap the Action Button.");
            }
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

        [UnityTest]
        public IEnumerator GeneratedSceneAutomaticallyUsesUnifiedTransparentYAxisSorting()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var worldCamera = SingleComponent<CameraFollow>().GetComponent<Camera>();
            Assert.That(worldCamera.transparencySortMode, Is.EqualTo(TransparencySortMode.CustomAxis));
            Assert.That(worldCamera.transparencySortAxis, Is.EqualTo(Vector3.up));

            var kaiRenderer = SingleObjectNamed("Player").GetComponent<MeshRenderer>();
            Assert.That(kaiRenderer.sortingOrder, Is.EqualTo(10));
            AssertTransparent(kaiRenderer);

            var highDecoration = GameObject.Find("World/Grid/High Decoration").GetComponent<Renderer>();
            Assert.That(highDecoration.sortingOrder, Is.EqualTo(10));
            AssertTransparent(highDecoration);

            AssertLandmarkSorting(
                "ready-to-go",
                new[] { "Dock", "Life Jacket Body", "Life Jacket Belt" },
                new[] { 0, 1, 2 });
            AssertLandmarkSorting(
                "eyes-up",
                new[] { "Bench Left", "Table Top", "Watcher Sign" },
                new[] { 0, 1, 2 });
            AssertLandmarkSorting(
                "help-safely",
                new[] { "Station Post", "Ring White", "Ring Red", "Ring Center" },
                new[] { 0, 1, 2, 3 });
        }

        [UnityTest]
        public IEnumerator GeneratedSceneObstacleSolidsStopKaiAtTheirVisibleFootprint()
        {
            foreach (var solidPath in ObstacleSolidPaths)
            {
                SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
                yield return null;

                var player = SingleComponent<PlayerController>();
                var playerCollider = player.GetComponent<Collider2D>();
                var body = player.GetComponent<Rigidbody2D>();
                var solid = GameObject.Find(solidPath).GetComponent<Collider2D>();
                Assert.That(solid, Is.Not.Null, $"Expected solid collider at {solidPath}.");

                player.enabled = false;
                body.position = new Vector2(
                    solid.bounds.min.x - playerCollider.bounds.extents.x - 0.05f,
                    solid.bounds.center.y);
                body.linearVelocity = Vector2.right * 8f;
                Physics2D.SyncTransforms();
                yield return WaitForPhysicsSteps(10);

                Assert.That(playerCollider.bounds.max.x, Is.LessThanOrEqualTo(solid.bounds.min.x + 0.02f), solidPath);
            }
        }

        [UnityTest]
        public IEnumerator GeneratedSceneLandmarkPromptActivatesBeforeKaiTouchesItsSolidBody()
        {
            SceneManager.LoadScene(SceneName, LoadSceneMode.Single);
            yield return null;

            var player = SingleComponent<PlayerController>();
            var playerCollider = player.GetComponent<Collider2D>();
            var body = player.GetComponent<Rigidbody2D>();
            var landmark = GameObject.Find("World/Landmarks/ready-to-go");
            var solid = landmark.transform.Find("Solid Collider").GetComponent<Collider2D>();
            var trigger = landmark.transform.Find("Interaction Zone").GetComponent<Collider2D>();
            var prompt = landmark.transform.Find("Interaction Prompt").gameObject;
            Assert.That(solid, Is.Not.Null);
            Assert.That(trigger, Is.Not.Null);

            player.enabled = false;
            body.position = new Vector2(trigger.bounds.max.x - 0.1f, trigger.bounds.center.y);
            body.linearVelocity = Vector2.zero;
            Physics2D.SyncTransforms();
            yield return new WaitForFixedUpdate();

            Assert.That(prompt.activeSelf, Is.True);
            Assert.That(playerCollider.bounds.Intersects(solid.bounds), Is.False);
        }

        private static IEnumerator WaitForPhysicsSteps(int count)
        {
            for (var index = 0; index < count; index++)
            {
                yield return new WaitForFixedUpdate();
            }
        }

        private static bool IsInside(RectTransform child, RectTransform parent)
        {
            var childCorners = new Vector3[4];
            var parentCorners = new Vector3[4];
            child.GetWorldCorners(childCorners);
            parent.GetWorldCorners(parentCorners);
            return childCorners.All(corner =>
                corner.x >= parentCorners[0].x && corner.x <= parentCorners[2].x &&
                corner.y >= parentCorners[0].y && corner.y <= parentCorners[2].y);
        }

        private static bool Overlaps(RectTransform first, RectTransform second)
        {
            var firstCorners = new Vector3[4];
            var secondCorners = new Vector3[4];
            first.GetWorldCorners(firstCorners);
            second.GetWorldCorners(secondCorners);
            return firstCorners[0].x < secondCorners[2].x && firstCorners[2].x > secondCorners[0].x &&
                   firstCorners[0].y < secondCorners[2].y && firstCorners[2].y > secondCorners[0].y;
        }

        private static void AssertTransparent(Renderer renderer)
        {
            Assert.That(renderer.sharedMaterial, Is.Not.Null, renderer.name);
            Assert.That(
                renderer.sharedMaterial.renderQueue,
                Is.GreaterThanOrEqualTo((int)RenderQueue.Transparent),
                renderer.name);
        }

        private static void AssertLandmarkSorting(string chapterId, string[] childNames, int[] sortingOrders)
        {
            var visual = GameObject.Find($"World/Landmarks/{chapterId}/Visual");
            var sortingGroup = visual.GetComponent<SortingGroup>();
            Assert.That(sortingGroup, Is.Not.Null, chapterId);
            Assert.That(sortingGroup.sortingOrder, Is.EqualTo(10), chapterId);
            Assert.That(childNames, Has.Length.EqualTo(sortingOrders.Length), chapterId);

            for (var index = 0; index < childNames.Length; index++)
            {
                var renderer = visual.transform.Find(childNames[index]).GetComponent<MeshRenderer>();
                Assert.That(renderer.sortingOrder, Is.EqualTo(sortingOrders[index]), childNames[index]);
                AssertTransparent(renderer);
            }
        }

        private static void AssertRecapOrder(string recap, params string[] labels)
        {
            var previousIndex = -1;
            foreach (var label in labels)
            {
                var labelIndex = recap.IndexOf(label, System.StringComparison.Ordinal);
                Assert.That(labelIndex, Is.GreaterThan(previousIndex), $"Expected recap label: {label}");
                previousIndex = labelIndex;
            }
        }

        private static string Text(GameObject gameObject)
        {
            var text = gameObject.GetComponent("TextMeshProUGUI");
            Assert.That(text, Is.Not.Null, $"Expected {gameObject.name} to render with TextMeshProUGUI.");
            return (string)text.GetType().GetProperty("text").GetValue(text);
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
