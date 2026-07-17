using System;
using System.Collections.Generic;
using System.Linq;

namespace LakeSafe.Kai
{
    public sealed class StoryCampaignProgress
    {
        private readonly HashSet<string> required;
        private readonly HashSet<string> completed = new HashSet<string>(StringComparer.Ordinal);

        public StoryCampaignProgress(IEnumerable<string> requiredChapterIds)
        {
            if (requiredChapterIds == null)
            {
                throw new ArgumentNullException(nameof(requiredChapterIds));
            }

            var ids = requiredChapterIds.Select(id => StoryChoice.RequireText(id, nameof(requiredChapterIds))).ToArray();
            required = new HashSet<string>(ids, StringComparer.Ordinal);
            if (ids.Length == 0 || required.Count != ids.Length)
            {
                throw new ArgumentException("Required chapter IDs must be non-empty and unique.", nameof(requiredChapterIds));
            }
        }

        public bool AllComplete => completed.Count == required.Count;

        public bool Complete(string chapterId)
        {
            var id = StoryChoice.RequireText(chapterId, nameof(chapterId));
            if (!required.Contains(id))
            {
                throw new ArgumentException("The chapter is not part of this campaign.", nameof(chapterId));
            }

            return completed.Add(id);
        }

        public bool IsComplete(string chapterId)
        {
            var id = StoryChoice.RequireText(chapterId, nameof(chapterId));
            if (!required.Contains(id))
            {
                throw new ArgumentException("The chapter is not part of this campaign.", nameof(chapterId));
            }

            return completed.Contains(id);
        }
    }
}
