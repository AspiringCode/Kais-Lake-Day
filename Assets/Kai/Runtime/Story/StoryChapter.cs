using System;
using System.Collections.Generic;
using System.Linq;

namespace LakeSafe.Kai
{
    public sealed class StoryChapter
    {
        public StoryChapter(string id, string title, IEnumerable<StoryBeat> beats)
        {
            Id = StoryChoice.RequireText(id, nameof(id));
            Title = StoryChoice.RequireText(title, nameof(title));
            Beats = CopyBeats(beats);
        }

        public string Id { get; }
        public string Title { get; }
        public IReadOnlyList<StoryBeat> Beats { get; }

        private static IReadOnlyList<StoryBeat> CopyBeats(IEnumerable<StoryBeat> beats)
        {
            if (beats == null)
            {
                throw new ArgumentNullException(nameof(beats));
            }

            var copy = beats.ToArray();
            if (copy.Length == 0 || copy.Any(beat => beat == null))
            {
                throw new ArgumentException("A chapter requires beats.", nameof(beats));
            }

            if (copy.Select(beat => beat.Id).Distinct(StringComparer.Ordinal).Count() != copy.Length)
            {
                throw new ArgumentException("Beat IDs must be unique.", nameof(beats));
            }

            return Array.AsReadOnly(copy);
        }
    }
}
