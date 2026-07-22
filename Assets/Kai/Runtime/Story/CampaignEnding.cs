using System;
using System.Collections.Generic;
using System.Linq;

namespace LakeSafe.Kai
{
    public sealed class CampaignEnding
    {
        public CampaignEnding(EndingTheme theme, string title, string summary, IEnumerable<SafeChoiceRecord> choices)
        {
            if (choices == null) throw new ArgumentNullException(nameof(choices));
            var copy = choices.ToArray();
            if (copy.Any(choice => choice == null))
                throw new ArgumentException("Ending choices cannot contain null.", nameof(choices));

            Theme = theme;
            Title = StoryChoice.RequireText(title, nameof(title));
            Summary = StoryChoice.RequireText(summary, nameof(summary));
            Choices = Array.AsReadOnly(copy);
        }

        public EndingTheme Theme { get; }
        public string Title { get; }
        public string Summary { get; }
        public IReadOnlyList<SafeChoiceRecord> Choices { get; }
    }
}
