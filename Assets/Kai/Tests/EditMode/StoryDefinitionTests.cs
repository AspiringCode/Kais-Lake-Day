using System;
using System.Linq;
using NUnit.Framework;

namespace LakeSafe.Kai.Tests
{
    public sealed class StoryDefinitionTests
    {
        [Test]
        public void ValidChapterPreservesBeatOrder()
        {
            var first = Beat("fit", Choice("snug", true), Choice("loose", false));
            var second = Beat("check", Choice("adult", true), Choice("alone", false));

            var chapter = new StoryChapter("ready", "Ready to Go", new[] { first, second });

            Assert.That(chapter.Beats[0].Id, Is.EqualTo("fit"));
            Assert.That(chapter.Beats[1].Id, Is.EqualTo("check"));
        }

        [Test]
        public void BlankChapterIdIsRejected()
        {
            Assert.Throws<ArgumentException>(() => new StoryChapter(" ", "Ready", new[] { Beat("fit", Choice("snug", true)) }));
        }

        [Test]
        public void DuplicateChoiceIdsAreRejected()
        {
            Assert.Throws<ArgumentException>(() => Beat("fit", Choice("same", true), Choice("same", false)));
        }

        [Test]
        public void BeatAcceptsTwoSafeChoices()
        {
            var beat = new StoryBeat("watch", "Choose", new[]
            {
                new StoryChoice("prepare", "Prepare", true, "Ready.", EndingTheme.Prepared),
                new StoryChoice("guide", "Guide", true, "Helpful.", EndingTheme.Guide),
                new StoryChoice("unsafe", "Unsafe", false, "Try again.", EndingTheme.None)
            });

            Assert.That(beat.Choices.Count(choice => choice.IsCorrect), Is.EqualTo(2));
        }

        [TestCase(true, EndingTheme.None)]
        [TestCase(false, EndingTheme.Prepared)]
        public void ChoiceRejectsInconsistentSafetyTheme(bool safe, EndingTheme theme)
        {
            Assert.Throws<ArgumentException>(() =>
                new StoryChoice("choice", "Choice", safe, "Feedback", theme));
        }

        [Test]
        public void BeatRequiresAtLeastOneSafeChoice()
        {
            var choices = new[] { Choice("a", false), Choice("b", false) };

            Assert.Throws<ArgumentException>(() => Beat("fit", choices));
        }

        private static StoryBeat Beat(string id, params StoryChoice[] choices) =>
            new StoryBeat(id, "Choose safely", choices);

        private static StoryChoice Choice(string id, bool correct) =>
            new StoryChoice(id, id, correct, correct ? "Good choice." : "Try again safely.",
                correct ? EndingTheme.Prepared : EndingTheme.None);
    }
}
