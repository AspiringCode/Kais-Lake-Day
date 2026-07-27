using System;
using System.Collections.Generic;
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

        [TestCase(EndingTheme.Prepared, EndingOutcome.PreparedProtector)]
        [TestCase(EndingTheme.Steward, EndingOutcome.ThoughtfulLakeSteward)]
        [TestCase(EndingTheme.Guide, EndingOutcome.HelpfulTrailGuide)]
        public void ResolveMapsUniqueLeaderToExplicitOutcome(
            EndingTheme theme,
            EndingOutcome expected)
        {
            var ending = EndingResolver.Resolve(true, DominantHistory(theme));

            Assert.That(ending.Outcome, Is.EqualTo(expected));
        }

        [Test]
        public void ResolveMapsTieToChampionWithoutTreatingItAsUnresolved()
        {
            var ending = EndingResolver.Resolve(true, TiedHistory());

            Assert.That(ending.Outcome, Is.EqualTo(EndingOutcome.LakeSafeChampion));
            Assert.That(ending.Theme, Is.EqualTo(EndingTheme.None));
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

        private static IEnumerable<SafeChoiceRecord> DominantHistory(EndingTheme theme)
        {
            var other = theme == EndingTheme.Prepared
                ? EndingTheme.Steward
                : EndingTheme.Prepared;
            return new[]
            {
                Record(theme, "lead-1"),
                Record(theme, "lead-2"),
                Record(other, "other")
            };
        }

        private static IEnumerable<SafeChoiceRecord> TiedHistory() => new[]
        {
            Record(EndingTheme.Prepared, "prepared"),
            Record(EndingTheme.Steward, "steward")
        };
    }
}
