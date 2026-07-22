using System;
using NUnit.Framework;

namespace LakeSafe.Kai.Tests
{
    public sealed class EndingResolverTests
    {
        [TestCase(EndingTheme.Prepared, EndingTheme.Guide, "Prepared Protector")]
        [TestCase(EndingTheme.Steward, EndingTheme.Prepared, "Thoughtful Lake Steward")]
        [TestCase(EndingTheme.Guide, EndingTheme.Steward, "Helpful Trail Guide")]
        public void ResolveReturnsTitleForUniqueLeadingTheme(
            EndingTheme leadingTheme,
            EndingTheme otherTheme,
            string expectedTitle)
        {
            var ending = EndingResolver.Resolve(true, new[]
            {
                Record(leadingTheme, "first"),
                Record(leadingTheme, "second"),
                Record(otherTheme, "third")
            });

            Assert.That(ending.Theme, Is.EqualTo(leadingTheme));
            Assert.That(ending.Title, Is.EqualTo(expectedTitle));
        }

        [TestCase(EndingTheme.Prepared, EndingTheme.Steward)]
        [TestCase(EndingTheme.Prepared, EndingTheme.Steward, EndingTheme.Guide)]
        public void ResolveReturnsChampionForTiedPositiveThemes(params EndingTheme[] themes)
        {
            var choices = themes.Length == 2
                ? new[]
                {
                    Record(themes[0], "first"),
                    Record(themes[0], "second"),
                    Record(themes[1], "third"),
                    Record(themes[1], "fourth")
                }
                : new[]
                {
                    Record(themes[0], "first"),
                    Record(themes[1], "second"),
                    Record(themes[2], "third")
                };
            var ending = EndingResolver.Resolve(true, choices);

            Assert.That(ending.Theme, Is.EqualTo(EndingTheme.None));
            Assert.That(ending.Title, Is.EqualTo("LakeSafe Champion"));
        }

        [Test]
        public void ResolveRejectsIncompleteCampaign()
        {
            Assert.Throws<InvalidOperationException>(() =>
                EndingResolver.Resolve(false, new[] { Record(EndingTheme.Prepared, "first") }));
        }

        [Test]
        public void ResolveRejectsEmptyCompletedHistory()
        {
            Assert.Throws<InvalidOperationException>(() =>
                EndingResolver.Resolve(true, Array.Empty<SafeChoiceRecord>()));
        }

        private static SafeChoiceRecord Record(EndingTheme theme, string beatId) =>
            new SafeChoiceRecord(
                "chapter",
                beatId,
                new StoryChoice($"choice-{beatId}", "Choice", true, "Feedback", theme));
    }
}
