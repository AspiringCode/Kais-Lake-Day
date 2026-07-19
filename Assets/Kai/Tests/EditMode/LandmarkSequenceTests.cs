using System;
using NUnit.Framework;

namespace LakeSafe.Kai.Tests
{
    public sealed class LandmarkSequenceTests
    {
        [Test]
        public void SequenceExposesOneAvailableLandmarkAtATime()
        {
            var sequence = new LandmarkSequence(new[] { "ready", "eyes", "help" });
            Assert.That(sequence.GetStatus("ready"), Is.EqualTo(LandmarkStatus.Available));
            Assert.That(sequence.GetStatus("eyes"), Is.EqualTo(LandmarkStatus.Waiting));
            Assert.That(sequence.Complete("ready"), Is.True);
            Assert.That(sequence.GetStatus("ready"), Is.EqualTo(LandmarkStatus.Complete));
            Assert.That(sequence.NextChapterId, Is.EqualTo("eyes"));
        }

        [Test]
        public void SequenceRejectsOutOfOrderCompletionAndDuplicateIds()
        {
            var sequence = new LandmarkSequence(new[] { "ready", "eyes" });
            Assert.Throws<InvalidOperationException>(() => sequence.Complete("eyes"));
            Assert.Throws<ArgumentException>(() => new LandmarkSequence(new[] { "ready", "ready" }));
        }

        [Test]
        public void CompletingEveryLandmarkIsIdempotentAtTheCurrentStop()
        {
            var sequence = new LandmarkSequence(new[] { "ready" });
            Assert.That(sequence.Complete("ready"), Is.True);
            Assert.That(sequence.Complete("ready"), Is.False);
            Assert.That(sequence.AllComplete, Is.True);
            Assert.That(sequence.NextChapterId, Is.Null);
        }
    }
}
