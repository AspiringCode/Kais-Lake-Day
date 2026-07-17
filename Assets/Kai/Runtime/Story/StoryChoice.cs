using System;

namespace LakeSafe.Kai
{
    public sealed class StoryChoice
    {
        public StoryChoice(string id, string label, bool isCorrect, string feedback)
        {
            Id = RequireText(id, nameof(id));
            Label = RequireText(label, nameof(label));
            IsCorrect = isCorrect;
            Feedback = RequireText(feedback, nameof(feedback));
        }

        public string Id { get; }
        public string Label { get; }
        public bool IsCorrect { get; }
        public string Feedback { get; }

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
