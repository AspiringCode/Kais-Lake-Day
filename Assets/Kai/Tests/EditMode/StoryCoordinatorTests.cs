using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class StoryCoordinatorTests
    {
        [Test]
        public void CoordinatorRejectsSecondActiveChapterAndUnknownIds()
        {
            var coordinator = new StoryCoordinator(new[] { Chapter("ready"), Chapter("eyes") });
            coordinator.Begin("ready");
            Assert.Throws<InvalidOperationException>(() => coordinator.Begin("eyes"));
            Assert.Throws<ArgumentException>(() => new StoryCoordinator(new[] { Chapter("ready") }).Begin("missing"));
        }

        [Test]
        public void CompletingEveryChapterCompletesCampaign()
        {
            var coordinator = new StoryCoordinator(new[] { Chapter("ready"), Chapter("eyes") });
            coordinator.Begin("ready");
            coordinator.Submit("safe");
            Assert.That(coordinator.HasActiveChapter, Is.False);
            Assert.That(coordinator.AllComplete, Is.False);
            coordinator.Begin("eyes");
            var result = coordinator.Submit("safe");
            Assert.That(result.ChapterCompleted, Is.True);
            Assert.That(coordinator.AllComplete, Is.True);
        }

        [Test]
        public void CoordinatorRecordsSafeChoicesInSubmissionOrder()
        {
            var coordinator = new StoryCoordinator(new[]
            {
                new StoryChapter("ready", "Ready", new[]
                {
                    new StoryBeat("first", "First", new[]
                    {
                        new StoryChoice("prepared", "Prepared", true, "Good.", EndingTheme.Prepared),
                        new StoryChoice("unsafe", "Unsafe", false, "Try again.", EndingTheme.None)
                    }),
                    new StoryBeat("second", "Second", new[]
                    {
                        new StoryChoice("guide", "Guide", true, "Good.", EndingTheme.Guide)
                    })
                })
            });
            coordinator.Begin("ready");

            coordinator.Submit("unsafe");
            coordinator.Submit("prepared");
            coordinator.Submit("guide");

            Assert.That(coordinator.SafeChoices.Select(choice => choice.ChoiceId),
                Is.EqualTo(new[] { "prepared", "guide" }));
            Assert.That(coordinator.SafeChoices.Select(choice => choice.BeatId),
                Is.EqualTo(new[] { "first", "second" }));
        }

        [Test]
        public void DirectorResolvesEndingAfterCampaignCompletion()
        {
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            var directorObject = new GameObject("Director");
            try
            {
                asset.Configure("ready", "Ready", new[]
                {
                    new StoryChapterAsset.BeatData("fit", "Fit", new[]
                    {
                        new StoryChapterAsset.ChoiceData(
                            "snug",
                            "Wear a snug life jacket",
                            true,
                            "A snug life jacket helps keep you afloat.",
                            EndingTheme.Prepared)
                    })
                });
                var director = directorObject.AddComponent<StoryDirector>();
                director.Configure(new[] { asset });
                director.Begin("ready");
                director.Submit("snug");

                var ending = director.ResolveEnding();

                Assert.That(ending.Title, Is.EqualTo("Prepared Protector"));
                Assert.That(ending.Choices.Select(choice => choice.ChoiceId), Is.EqualTo(new[] { "snug" }));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(directorObject);
                UnityEngine.Object.DestroyImmediate(asset);
            }
        }

        private static StoryChapter Chapter(string id) => new StoryChapter(id, id, new[]
        {
            new StoryBeat("beat", "Choose", new[]
            {
                new StoryChoice("safe", "Safe", true, "Good.", EndingTheme.Prepared),
                new StoryChoice("unsafe", "Unsafe", false, "Try again.", EndingTheme.None)
            })
        });
    }
}
