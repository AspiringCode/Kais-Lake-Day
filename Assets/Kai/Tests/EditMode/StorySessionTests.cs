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

        [Test]
        public void SafeChoicesAdvanceAndUnsafeChoiceKeepsCurrentBeat()
        {
            var preparedChapter = ChapterWithTwoSafeChoices();
            var preparedChoice = preparedChapter.Beats[0].Choices[0];
            var preparedSession = new StorySession(preparedChapter);
            var prepared = preparedSession.Submit("prepared");

            Assert.That(prepared.BeatAdvanced, Is.True);
            Assert.That(prepared.AcceptedChoice, Is.SameAs(preparedChoice));

            var guideChapter = ChapterWithTwoSafeChoices();
            var guideChoice = guideChapter.Beats[0].Choices[1];
            var guideSession = new StorySession(guideChapter);
            var guide = guideSession.Submit("guide");

            Assert.That(guide.BeatAdvanced, Is.True);
            Assert.That(guide.AcceptedChoice, Is.SameAs(guideChoice));

            var unsafeSession = new StorySession(ChapterWithTwoSafeChoices());
            var unsafeResult = unsafeSession.Submit("unsafe");

            Assert.That(unsafeResult.BeatAdvanced, Is.False);
            Assert.That(unsafeResult.AcceptedChoice, Is.Null);
            Assert.That(unsafeSession.CurrentBeat.Id, Is.EqualTo("watch"));
        }

        private static StoryChapter Chapter() => new StoryChapter(
            "help-safely",
            "Help Safely",
            new[]
            {
                new StoryBeat("call", "What first?", new[]
                {
                    new StoryChoice("call-help", "Call for help", true, "Help is coming.", EndingTheme.Prepared),
                    new StoryChoice("jump-in", "Jump in", false, "Stay on shore and call for help.", EndingTheme.None)
                }),
                new StoryBeat("throw", "What next?", new[]
                {
                    new StoryChoice("throw-ring", "Throw a ring", true, "Keep helping from shore.", EndingTheme.Prepared),
                    new StoryChoice("swim", "Swim out", false, "Stay on shore.", EndingTheme.None)
                })
            });

        private static StoryChapter ChapterWithTwoSafeChoices() => new StoryChapter(
            "watching",
            "Watching",
            new[]
            {
                new StoryBeat("watch", "Choose", new[]
                {
                    new StoryChoice("prepared", "Prepare", true, "Ready.", EndingTheme.Prepared),
                    new StoryChoice("guide", "Guide", true, "Helpful.", EndingTheme.Guide),
                    new StoryChoice("unsafe", "Unsafe", false, "Try again.", EndingTheme.None)
                })
            });
    }
}
