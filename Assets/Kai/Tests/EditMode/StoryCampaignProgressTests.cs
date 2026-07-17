using System;
using NUnit.Framework;

namespace LakeSafe.Kai.Tests
{
    public sealed class StoryCampaignProgressTests
    {
        [Test]
        public void AllCompleteRequiresEveryChapter()
        {
            var progress = new StoryCampaignProgress(new[] { "ready", "eyes", "help" });
            progress.Complete("ready");
            progress.Complete("eyes");
            Assert.That(progress.AllComplete, Is.False);

            progress.Complete("help");
            Assert.That(progress.AllComplete, Is.True);
        }

        [Test]
        public void DuplicateCompletionIsIdempotent()
        {
            var progress = new StoryCampaignProgress(new[] { "ready" });
            Assert.That(progress.Complete("ready"), Is.True);
            Assert.That(progress.Complete("ready"), Is.False);
            Assert.That(progress.IsComplete("ready"), Is.True);
        }

        [Test]
        public void UnknownAndDuplicateRequiredIdsAreRejected()
        {
            var progress = new StoryCampaignProgress(new[] { "ready" });
            Assert.Throws<ArgumentException>(() => progress.Complete("unknown"));
            Assert.Throws<ArgumentException>(() => new StoryCampaignProgress(new[] { "ready", "ready" }));
        }
    }
}
