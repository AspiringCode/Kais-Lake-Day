using System;
using System.Collections.Generic;
using System.Linq;

namespace LakeSafe.Kai
{
    public static class EndingResolver
    {
        public static CampaignEnding Resolve(bool campaignComplete, IEnumerable<SafeChoiceRecord> choices)
        {
            if (choices == null) throw new ArgumentNullException(nameof(choices));
            var copy = choices.ToArray();
            if (copy.Any(choice => choice == null))
                throw new ArgumentException("Ending choices cannot contain null.", nameof(choices));
            if (!campaignComplete)
                throw new InvalidOperationException("The campaign must be complete before resolving an ending.");
            if (copy.Length == 0)
                throw new InvalidOperationException("Completed campaigns require safe choice history.");

            var themeCounts = copy
                .Where(choice => choice.EndingTheme != EndingTheme.None)
                .GroupBy(choice => choice.EndingTheme)
                .Select(group => new { Theme = group.Key, Count = group.Count() })
                .ToArray();
            var highestCount = themeCounts.Max(group => group.Count);
            var leadingThemes = themeCounts.Where(group => group.Count == highestCount).ToArray();
            var theme = leadingThemes.Length == 1 ? leadingThemes[0].Theme : EndingTheme.None;
            var outcome = theme switch
            {
                EndingTheme.Prepared => EndingOutcome.PreparedProtector,
                EndingTheme.Steward => EndingOutcome.ThoughtfulLakeSteward,
                EndingTheme.Guide => EndingOutcome.HelpfulTrailGuide,
                _ => EndingOutcome.LakeSafeChampion
            };

            var content = theme switch
            {
                EndingTheme.Prepared => ("Prepared Protector", "Kai planned ahead and made choices that help everyone arrive ready."),
                EndingTheme.Steward => ("Thoughtful Lake Steward", "Kai paid attention to the lake and cared for everyone sharing it."),
                EndingTheme.Guide => ("Helpful Trail Guide", "Kai communicated clearly and helped others choose safer actions."),
                _ => ("LakeSafe Champion", "Kai balanced preparation, awareness, and helpful leadership all day.")
            };
            return new CampaignEnding(outcome, theme, content.Item1, content.Item2, copy);
        }
    }
}
