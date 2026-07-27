using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LakeSafe.Kai
{
    [CreateAssetMenu(menuName = "LakeSafe/Kai/Ending Presentation Catalog")]
    public sealed class EndingPresentationCatalog : ScriptableObject
    {
        private static readonly EndingOutcome[] RequiredOutcomes =
            Enum.GetValues(typeof(EndingOutcome)).Cast<EndingOutcome>().ToArray();

        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private EndingOutcome outcome;
            [SerializeField] private Sprite hero;
            [SerializeField] private string title;
            [SerializeField, TextArea] private string line;
            [SerializeField, TextArea] private string description;
            [SerializeField] private Color accent;

            public EndingOutcome Outcome => outcome;
            public Sprite Hero => hero;
            public string Title => title;
            public string Line => line;
            public string Description => description;
            public Color Accent => accent;

            public Entry(
                EndingOutcome outcome,
                Sprite hero,
                string title,
                string line,
                string description,
                Color accent)
            {
                this.outcome = outcome;
                this.hero = hero != null
                    ? hero
                    : throw new ArgumentNullException(nameof(hero));
                this.title = RequireText(title, nameof(title));
                this.line = RequireText(line, nameof(line));
                this.description = RequireText(description, nameof(description));
                this.accent = accent;
            }

            private static string RequireText(string value, string name)
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Value cannot be blank.", name);
                return value.Trim();
            }
        }

        [SerializeField] private Entry[] entries;
        private Dictionary<EndingOutcome, Entry> lookup;

        public void Configure(IEnumerable<Entry> configuredEntries)
        {
            if (configuredEntries == null)
                throw new ArgumentNullException(nameof(configuredEntries));
            var copy = configuredEntries.ToArray();
            var validationError = ValidationError(copy);
            if (validationError != null)
                throw new ArgumentException(validationError, nameof(configuredEntries));
            entries = copy;
            lookup = entries.ToDictionary(entry => entry.Outcome);
        }

        public Entry Get(EndingOutcome outcome)
        {
            var validationError = ValidationError(entries);
            if (validationError != null)
                throw new InvalidOperationException(validationError);

            if (lookup == null)
                lookup = entries.ToDictionary(entry => entry.Outcome);
            if (!lookup.TryGetValue(outcome, out var entry))
                throw new InvalidOperationException($"Missing ending presentation: {outcome}");
            return entry;
        }

        private static string ValidationError(Entry[] candidateEntries)
        {
            if (candidateEntries == null || candidateEntries.Length != RequiredOutcomes.Length)
                return "Ending catalog requires exactly four entries.";
            if (candidateEntries.Any(entry => entry == null))
                return "Ending catalog contains a null entry.";

            foreach (var entry in candidateEntries)
            {
                if (entry.Hero == null)
                    return $"Ending presentation for {entry.Outcome} requires a hero sprite.";
                if (string.IsNullOrWhiteSpace(entry.Title))
                    return $"Ending presentation for {entry.Outcome} requires a title.";
                if (string.IsNullOrWhiteSpace(entry.Line))
                    return $"Ending presentation for {entry.Outcome} requires a line.";
                if (string.IsNullOrWhiteSpace(entry.Description))
                    return $"Ending presentation for {entry.Outcome} requires a description.";
            }

            var configuredOutcomes = candidateEntries.Select(entry => entry.Outcome).ToArray();
            if (configuredOutcomes.Distinct().Count() != configuredOutcomes.Length ||
                !new HashSet<EndingOutcome>(configuredOutcomes).SetEquals(RequiredOutcomes))
            {
                return "Ending outcomes must be complete and unique declared EndingOutcome values.";
            }

            return null;
        }
    }
}
