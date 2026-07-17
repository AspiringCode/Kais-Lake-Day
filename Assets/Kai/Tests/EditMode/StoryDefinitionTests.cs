using System;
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

        [TestCase(0)]
        [TestCase(2)]
        public void BeatRequiresExactlyOneCorrectChoice(int correctCount)
        {
            var choices = correctCount == 0
                ? new[] { Choice("a", false), Choice("b", false) }
                : new[] { Choice("a", true), Choice("b", true) };

            Assert.Throws<ArgumentException>(() => Beat("fit", choices));
        }

        private static StoryBeat Beat(string id, params StoryChoice[] choices) =>
            new StoryBeat(id, "Choose safely", choices);

        private static StoryChoice Choice(string id, bool correct) =>
            new StoryChoice(id, id, correct, correct ? "Good choice." : "Try again safely.");
    }
}
