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
        public void SequenceRejectsNullBlankAndEmptyChapterIds()
        {
            Assert.Throws<ArgumentNullException>(() => new LandmarkSequence(null));
            Assert.Throws<ArgumentException>(() => new LandmarkSequence(new string[] { null }));
            Assert.Throws<ArgumentException>(() => new LandmarkSequence(new[] { string.Empty }));
            Assert.Throws<ArgumentException>(() => new LandmarkSequence(new[] { "  " }));
            Assert.Throws<ArgumentException>(() => new LandmarkSequence(Array.Empty<string>()));
        }

        [Test]
        public void SequenceUsesOrdinalCaseSensitiveChapterIds()
        {
            var sequence = new LandmarkSequence(new[] { "ready", "READY" });
            Assert.That(sequence.GetStatus("ready"), Is.EqualTo(LandmarkStatus.Available));
            Assert.That(sequence.GetStatus("READY"), Is.EqualTo(LandmarkStatus.Waiting));
        }

        [Test]
        public void SequenceRejectsUnknownIdsFromStatusAndCompletion()
        {
            var sequence = new LandmarkSequence(new[] { "ready" });
            Assert.Throws<ArgumentException>(() => sequence.GetStatus("unknown"));
            Assert.Throws<ArgumentException>(() => sequence.Complete("unknown"));
        }

        [Test]
        public void CompletingCurrentStopsMakesEachSuccessiveStopAvailable()
        {
            var sequence = new LandmarkSequence(new[] { "ready", "eyes", "help" });
            Assert.That(sequence.Complete("ready"), Is.True);
            Assert.That(sequence.GetStatus("eyes"), Is.EqualTo(LandmarkStatus.Available));
            Assert.That(sequence.GetStatus("help"), Is.EqualTo(LandmarkStatus.Waiting));

            Assert.That(sequence.Complete("eyes"), Is.True);
            Assert.That(sequence.GetStatus("help"), Is.EqualTo(LandmarkStatus.Available));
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
