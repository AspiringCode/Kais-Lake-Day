using System;
using NUnit.Framework;

namespace LakeSafe.Kai.Tests
{
    public sealed class StorySessionTests
    {
        [Test]
        public void IncorrectChoiceKeepsBeatAndAllowsRetry()
        {
            var session = new StorySession(Chapter());

            var wrong = session.Submit("jump-in");

            Assert.That(wrong.WasCorrect, Is.False);
            Assert.That(wrong.Feedback, Is.EqualTo("Stay on shore and call for help."));
            Assert.That(session.CurrentBeat.Id, Is.EqualTo("call"));

            var retry = session.Submit("call-help");
            Assert.That(retry.WasCorrect, Is.True);
            Assert.That(retry.BeatAdvanced, Is.True);
            Assert.That(session.CurrentBeat.Id, Is.EqualTo("throw"));
        }

        [Test]
        public void FinalCorrectChoiceCompletesChapter()
        {
            var session = new StorySession(Chapter());
            session.Submit("call-help");

            var result = session.Submit("throw-ring");

            Assert.That(result.ChapterCompleted, Is.True);
            Assert.That(session.IsComplete, Is.True);
            Assert.Throws<InvalidOperationException>(() => session.Submit("throw-ring"));
        }

        [Test]
        public void UnknownChoiceIsRejected()
        {
            Assert.Throws<ArgumentException>(() => new StorySession(Chapter()).Submit("missing"));
        }

        private static StoryChapter Chapter() => new StoryChapter(
            "help-safely",
            "Help Safely",
            new[]
            {
                new StoryBeat("call", "What first?", new[]
                {
                    new StoryChoice("call-help", "Call for help", true, "Help is coming."),
                    new StoryChoice("jump-in", "Jump in", false, "Stay on shore and call for help.")
                }),
                new StoryBeat("throw", "What next?", new[]
                {
                    new StoryChoice("throw-ring", "Throw a ring", true, "Keep helping from shore."),
                    new StoryChoice("swim", "Swim out", false, "Stay on shore.")
                })
            });
    }
}
