using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LakeSafe.Kai
{
    [CreateAssetMenu(menuName = "LakeSafe/Kai/Ending Presentation Catalog")]
    public sealed class EndingPresentationCatalog : ScriptableObject
    {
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
            if (copy.Length != Enum.GetValues(typeof(EndingOutcome)).Length)
                throw new ArgumentException("Ending catalog requires exactly four entries.",
                    nameof(configuredEntries));
            if (copy.Any(entry => entry == null) ||
                copy.Select(entry => entry.Outcome).Distinct().Count() != copy.Length)
                throw new ArgumentException("Ending outcomes must be complete and unique.",
                    nameof(configuredEntries));
            entries = copy;
            lookup = entries.ToDictionary(entry => entry.Outcome);
        }

        public Entry Get(EndingOutcome outcome)
        {
            if (lookup == null)
            {
                if (entries == null ||
                    entries.Length != Enum.GetValues(typeof(EndingOutcome)).Length ||
                    entries.Any(entry => entry == null) ||
                    entries.Select(entry => entry.Outcome).Distinct().Count() != entries.Length)
                {
                    throw new InvalidOperationException(
                        "Ending presentation catalog is incomplete or contains duplicates.");
                }
                lookup = entries.ToDictionary(entry => entry.Outcome);
            }
            if (!lookup.TryGetValue(outcome, out var entry))
                throw new InvalidOperationException($"Missing ending presentation: {outcome}");
            return entry;
        }
    }
}
