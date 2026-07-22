using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class LandmarkGuideTests
    {
        private readonly List<UnityEngine.Object> createdObjects = new List<UnityEngine.Object>();

        [TearDown]
        public void TearDown()
        {
            for (var index = createdObjects.Count - 1; index >= 0; index--)
            {
                UnityEngine.Object.DestroyImmediate(createdObjects[index]);
            }

            createdObjects.Clear();
        }

        [Test]
        public void ConfigureMakesOnlyFirstLandmarkAvailable()
        {
            var fixture = CreateThreeChapterFixture();

            Assert.That(fixture.Views[0].Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(fixture.Glows[0].activeSelf, Is.True);
            Assert.That(fixture.Checks[0].activeSelf, Is.False);
            Assert.That(fixture.Views[1].Status, Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(fixture.Glows[1].activeSelf, Is.False);
            Assert.That(fixture.Checks[1].activeSelf, Is.False);
            Assert.That(fixture.Views[2].Status, Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(fixture.Glows[2].activeSelf, Is.False);
            Assert.That(fixture.Checks[2].activeSelf, Is.False);
        }

        [Test]
        public void WaitingLandmarkRequestsReminderWithoutStartingLesson()
        {
            var fixture = CreateThreeChapterFixture();
            var eyesAnchor = CreateGameObject("Eyes Anchor").transform;
            string reminder = null;
            Transform reminderAnchor = null;
            fixture.Guide.ReminderRequested += (copy, anchor) =>
            {
                reminder = copy;
                reminderAnchor = anchor;
            };

            var started = fixture.Guide.TryInteract("eyes-up", eyesAnchor);

            Assert.That(started, Is.False);
            Assert.That(reminder, Is.EqualTo("Let's check our life jacket at the dock first."));
            Assert.That(reminderAnchor, Is.SameAs(eyesAnchor));
            Assert.That(fixture.Director.HasActiveChapter, Is.False);
        }

        [Test]
        public void AvailableLandmarkOpensLessonBeforePresentingBeat()
        {
            var fixture = CreateThreeChapterFixture();
            var readyAnchor = CreateGameObject("Ready Anchor").transform;
            var events = new List<string>();
            Transform openingAnchor = null;
            fixture.Guide.LessonOpening += anchor =>
            {
                events.Add("opening");
                openingAnchor = anchor;
            };
            fixture.Director.BeatPresented += _ => events.Add("beat");

            var started = fixture.Guide.TryInteract("ready-to-go", readyAnchor);

            Assert.That(started, Is.True);
            Assert.That(openingAnchor, Is.SameAs(readyAnchor));
            Assert.That(events, Is.EqualTo(new[] { "opening", "beat" }));
            Assert.That(fixture.Director.ActiveChapterId, Is.EqualTo("ready-to-go"));
        }

        [Test]
        public void CompletingChapterRefreshesLandmarkStatuses()
        {
            var fixture = CreateThreeChapterFixture();
            fixture.Guide.TryInteract("ready-to-go", null);

            fixture.Director.Submit("correct");

            Assert.That(fixture.Views[0].Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(fixture.Glows[0].activeSelf, Is.False);
            Assert.That(fixture.Checks[0].activeSelf, Is.True);
            Assert.That(fixture.Views[1].Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(fixture.Glows[1].activeSelf, Is.True);
            Assert.That(fixture.Checks[1].activeSelf, Is.False);
        }

        [Test]
        public void CompletedLandmarkRequestsCompletedReminder()
        {
            var fixture = CreateThreeChapterFixture();
            fixture.Guide.TryInteract("ready-to-go", null);
            fixture.Director.Submit("correct");
            string reminder = null;
            fixture.Guide.ReminderRequested += (copy, _) => reminder = copy;

            var started = fixture.Guide.TryInteract("ready-to-go", null);

            Assert.That(started, Is.False);
            Assert.That(reminder, Is.EqualTo("This lake-safety lesson is complete."));
        }

        [Test]
        public void ConfigureRejectsUnknownReminderChapter()
        {
            var director = CreateDirector(CreateChapter("unknown"));
            var view = CreateView("unknown", out _, out _);
            var guide = CreateGameObject("Guide").AddComponent<LandmarkGuide>();

            Assert.That(
                () => guide.Configure(director, new[] { "unknown" }, new[] { view }),
                Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void ViewEnablesOnlyTheVisualForItsStatus()
        {
            var view = CreateView("ready-to-go", out var glow, out var check);

            view.SetStatus(LandmarkStatus.Available);
            Assert.That(glow.activeSelf, Is.True);
            Assert.That(check.activeSelf, Is.False);

            view.SetStatus(LandmarkStatus.Complete);
            Assert.That(view.Status, Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(glow.activeSelf, Is.False);
            Assert.That(check.activeSelf, Is.True);

            view.SetStatus(LandmarkStatus.Waiting);
            Assert.That(glow.activeSelf, Is.False);
            Assert.That(check.activeSelf, Is.False);
        }

        [Test]
        public void SerializedConfigurationInitializesWhenGuideBecomesEnabled()
        {
            var asset = CreateChapter("ready-to-go");
            var director = CreateDirector(asset);
            var view = CreateView("ready-to-go", out var glow, out var check);
            var guideObject = CreateGameObject("Serialized Guide");
            guideObject.SetActive(false);
            var guide = guideObject.AddComponent<LandmarkGuide>();
            SetSerializedField(guide, "director", director);
            SetSerializedField(guide, "chapterOrder", new[] { "ready-to-go" });
            SetSerializedField(guide, "landmarkViews", new[] { view });

            guideObject.SetActive(true);
            InvokeOnEnable(guide);

            Assert.That(view.Status, Is.EqualTo(LandmarkStatus.Available));
            Assert.That(glow.activeSelf, Is.True);
            Assert.That(check.activeSelf, Is.False);
            Assert.That(guide.TryInteract("ready-to-go", null), Is.True);
        }

        private Fixture CreateThreeChapterFixture()
        {
            var order = new[] { "ready-to-go", "eyes-up", "help-safely" };
            var assets = new[]
            {
                CreateChapter(order[0]),
                CreateChapter(order[1]),
                CreateChapter(order[2])
            };
            var director = CreateDirector(assets);
            var views = new LandmarkView[order.Length];
            var glows = new GameObject[order.Length];
            var checks = new GameObject[order.Length];
            for (var index = 0; index < order.Length; index++)
            {
                views[index] = CreateView(order[index], out glows[index], out checks[index]);
            }

            var guide = CreateGameObject("Guide").AddComponent<LandmarkGuide>();
            guide.Configure(director, order, views);
            return new Fixture(director, guide, views, glows, checks);
        }

        private StoryDirector CreateDirector(params StoryChapterAsset[] assets)
        {
            var director = CreateGameObject("Director").AddComponent<StoryDirector>();
            director.Configure(assets);
            return director;
        }

        private StoryChapterAsset CreateChapter(string chapterId)
        {
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            createdObjects.Add(asset);
            asset.Configure(chapterId, chapterId, new[]
            {
                new StoryChapterAsset.BeatData("beat", "Choose", new[]
                {
                    new StoryChapterAsset.ChoiceData("correct", "Correct", true, "Good.", EndingTheme.Prepared),
                    new StoryChapterAsset.ChoiceData("incorrect", "Incorrect", false, "Try again.", EndingTheme.None)
                })
            });
            return asset;
        }

        private LandmarkView CreateView(string chapterId, out GameObject glow, out GameObject check)
        {
            var viewObject = CreateGameObject($"View - {chapterId}");
            glow = CreateGameObject($"Glow - {chapterId}");
            check = CreateGameObject($"Check - {chapterId}");
            var view = viewObject.AddComponent<LandmarkView>();
            view.Configure(chapterId, glow, check);
            return view;
        }

        private GameObject CreateGameObject(string name)
        {
            var gameObject = new GameObject(name);
            createdObjects.Add(gameObject);
            return gameObject;
        }

        private static void SetSerializedField<T>(LandmarkGuide guide, string fieldName, T value)
        {
            typeof(LandmarkGuide)
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(guide, value);
        }

        private static void InvokeOnEnable(LandmarkGuide guide)
        {
            typeof(LandmarkGuide)
                .GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.Invoke(guide, null);
        }

        private sealed class Fixture
        {
            public Fixture(
                StoryDirector director,
                LandmarkGuide guide,
                LandmarkView[] views,
                GameObject[] glows,
                GameObject[] checks)
            {
                Director = director;
                Guide = guide;
                Views = views;
                Glows = glows;
                Checks = checks;
            }

            public StoryDirector Director { get; }
            public LandmarkGuide Guide { get; }
            public LandmarkView[] Views { get; }
            public GameObject[] Glows { get; }
            public GameObject[] Checks { get; }
        }
    }
}
