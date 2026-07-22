using System;

namespace LakeSafe.Kai
{
    public sealed class StoryChoice
    {
        public StoryChoice(string id, string label, bool isCorrect, string feedback, EndingTheme endingTheme)
        {
            if (isCorrect && endingTheme == EndingTheme.None)
                throw new ArgumentException("A safe choice requires a positive ending theme.", nameof(endingTheme));
            if (!isCorrect && endingTheme != EndingTheme.None)
                throw new ArgumentException("An unsafe choice cannot contribute to an ending.", nameof(endingTheme));
            Id = RequireText(id, nameof(id));
            Label = RequireText(label, nameof(label));
            IsCorrect = isCorrect;
            Feedback = RequireText(feedback, nameof(feedback));
            EndingTheme = endingTheme;
        }

        public string Id { get; }
        public string Label { get; }
        public bool IsCorrect { get; }
        public string Feedback { get; }
        public EndingTheme EndingTheme { get; }

        internal static string RequireText(string value, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Value cannot be blank.", parameterName);
            }

            return value.Trim();
        }
    }
}
