using System;
using System.Linq;

namespace LakeSafe.Kai
{
    public sealed class StorySession
    {
        private readonly StoryChapter chapter;
        private int beatIndex;

        public StorySession(StoryChapter chapter)
        {
            this.chapter = chapter ?? throw new ArgumentNullException(nameof(chapter));
        }

        public StoryBeat CurrentBeat => IsComplete ? null : chapter.Beats[beatIndex];
        public bool IsComplete => beatIndex >= chapter.Beats.Count;

        public StoryResult Submit(string choiceId)
        {
            if (IsComplete)
            {
                throw new InvalidOperationException("The chapter is already complete.");
            }

            var id = StoryChoice.RequireText(choiceId, nameof(choiceId));
            var choice = CurrentBeat.Choices.SingleOrDefault(candidate => string.Equals(candidate.Id, id, StringComparison.Ordinal));
            if (choice == null)
            {
                throw new ArgumentException("The choice does not belong to the current beat.", nameof(choiceId));
            }

            if (!choice.IsCorrect)
            {
                return new StoryResult(false, choice.Feedback, false, false, null);
            }

            beatIndex++;
            return new StoryResult(true, choice.Feedback, true, IsComplete, choice);
        }
    }
}
