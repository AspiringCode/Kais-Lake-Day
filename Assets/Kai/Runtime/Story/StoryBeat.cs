using System;
using System.Collections.Generic;
using System.Linq;

namespace LakeSafe.Kai
{
    public sealed class StoryBeat
    {
        public StoryBeat(string id, string prompt, IEnumerable<StoryChoice> choices)
        {
            Id = StoryChoice.RequireText(id, nameof(id));
            Prompt = StoryChoice.RequireText(prompt, nameof(prompt));
            Choices = CopyChoices(choices);
        }

        public string Id { get; }
        public string Prompt { get; }
        public IReadOnlyList<StoryChoice> Choices { get; }

        private static IReadOnlyList<StoryChoice> CopyChoices(IEnumerable<StoryChoice> choices)
        {
            if (choices == null)
            {
                throw new ArgumentNullException(nameof(choices));
            }

            var copy = choices.ToArray();
            if (copy.Length == 0 || copy.Any(choice => choice == null))
            {
                throw new ArgumentException("A beat requires choices.", nameof(choices));
            }

            if (copy.Select(choice => choice.Id).Distinct(StringComparer.Ordinal).Count() != copy.Length)
            {
                throw new ArgumentException("Choice IDs must be unique.", nameof(choices));
            }

            if (copy.Count(choice => choice.IsCorrect) != 1)
            {
                throw new ArgumentException("A beat requires exactly one correct choice.", nameof(choices));
            }

            return Array.AsReadOnly(copy);
        }
    }
}
