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

            if (!copy.Any(choice => choice.IsCorrect))
            {
                throw new ArgumentException("A beat requires at least one safe choice.", nameof(choices));
            }

            return Array.AsReadOnly(copy);
        }
    }
}
