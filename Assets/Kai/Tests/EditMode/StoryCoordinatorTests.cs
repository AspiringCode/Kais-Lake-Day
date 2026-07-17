using System;
using NUnit.Framework;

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

        private static StoryChapter Chapter(string id) => new StoryChapter(id, id, new[]
        {
            new StoryBeat("beat", "Choose", new[]
            {
                new StoryChoice("safe", "Safe", true, "Good."),
                new StoryChoice("unsafe", "Unsafe", false, "Try again.")
            })
        });
    }
}
