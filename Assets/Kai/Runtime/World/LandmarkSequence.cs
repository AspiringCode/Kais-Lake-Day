using System;
using System.Collections.Generic;

namespace LakeSafe.Kai
{
    public enum LandmarkStatus
    {
        Available,
        Waiting,
        Complete
    }

    public sealed class LandmarkSequence
    {
        private readonly List<string> chapterIds = new List<string>();
        private readonly Dictionary<string, int> indexes = new Dictionary<string, int>(StringComparer.Ordinal);
        private int nextIndex;

        public LandmarkSequence(IEnumerable<string> chapterIds)
        {
            if (chapterIds == null)
            {
                throw new ArgumentNullException(nameof(chapterIds));
            }

            foreach (var chapterId in chapterIds)
            {
                if (string.IsNullOrWhiteSpace(chapterId))
                {
                    throw new ArgumentException("Chapter IDs must be non-blank.", nameof(chapterIds));
                }

                if (!indexes.TryAdd(chapterId, this.chapterIds.Count))
                {
                    throw new ArgumentException("Chapter IDs must be unique.", nameof(chapterIds));
                }

                this.chapterIds.Add(chapterId);
            }

            if (this.chapterIds.Count == 0)
            {
                throw new ArgumentException("At least one chapter ID is required.", nameof(chapterIds));
            }
        }

        public string NextChapterId => AllComplete ? null : chapterIds[nextIndex];

        public bool AllComplete => nextIndex == chapterIds.Count;

        public LandmarkStatus GetStatus(string chapterId)
        {
            var index = GetIndex(chapterId);
            if (index < nextIndex)
            {
                return LandmarkStatus.Complete;
            }

            return index == nextIndex ? LandmarkStatus.Available : LandmarkStatus.Waiting;
        }

        public bool Complete(string chapterId)
        {
            var index = GetIndex(chapterId);
            if (index < nextIndex)
            {
                return false;
            }

            if (index > nextIndex)
            {
                throw new InvalidOperationException("Only the available chapter can be completed.");
            }

            nextIndex++;
            return true;
        }

        private int GetIndex(string chapterId)
        {
            if (string.IsNullOrWhiteSpace(chapterId) || !indexes.TryGetValue(chapterId, out var index))
            {
                throw new ArgumentException("The chapter is not part of this sequence.", nameof(chapterId));
            }

            return index;
        }
    }
}
