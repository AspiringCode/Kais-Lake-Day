using System;
using System.Collections.Generic;
using System.Linq;

namespace LakeSafe.Kai
{
    public sealed class StoryCoordinator
    {
        private readonly IReadOnlyDictionary<string, StoryChapter> chapters;
        private readonly StoryCampaignProgress progress;
        private readonly List<SafeChoiceRecord> safeChoices = new List<SafeChoiceRecord>();
        private StorySession session;
        private string activeChapterId;

        public StoryCoordinator(IEnumerable<StoryChapter> chapters)
        {
            if (chapters == null) throw new ArgumentNullException(nameof(chapters));
            var copy = chapters.ToArray();
            if (copy.Length == 0 || copy.Any(chapter => chapter == null))
                throw new ArgumentException("A campaign requires chapters.", nameof(chapters));
            if (copy.Select(chapter => chapter.Id).Distinct(StringComparer.Ordinal).Count() != copy.Length)
                throw new ArgumentException("Chapter IDs must be unique.", nameof(chapters));
            this.chapters = copy.ToDictionary(chapter => chapter.Id, StringComparer.Ordinal);
            progress = new StoryCampaignProgress(this.chapters.Keys);
        }

        public bool HasActiveChapter => session != null;
        public string ActiveChapterId => activeChapterId;
        public StoryBeat ActiveBeat => session?.CurrentBeat;
        public bool AllComplete => progress.AllComplete;
        public IReadOnlyList<SafeChoiceRecord> SafeChoices => safeChoices.AsReadOnly();

        public bool IsComplete(string chapterId) => progress.IsComplete(chapterId);
        public CampaignEnding ResolveEnding() => EndingResolver.Resolve(AllComplete, safeChoices);

        public void Begin(string chapterId)
        {
            if (HasActiveChapter) throw new InvalidOperationException("Another chapter is active.");
            var id = StoryChoice.RequireText(chapterId, nameof(chapterId));
            if (!chapters.TryGetValue(id, out var chapter))
                throw new ArgumentException("Unknown chapter.", nameof(chapterId));
            if (progress.IsComplete(id)) return;
            activeChapterId = id;
            session = new StorySession(chapter);
        }

        public StoryResult Submit(string choiceId)
        {
            if (!HasActiveChapter) throw new InvalidOperationException("No chapter is active.");
            var chapterId = activeChapterId;
            var beatId = session.CurrentBeat.Id;
            var result = session.Submit(choiceId);
            if (result.BeatAdvanced && result.AcceptedChoice != null)
            {
                safeChoices.Add(new SafeChoiceRecord(chapterId, beatId, result.AcceptedChoice));
            }
            if (result.ChapterCompleted)
            {
                progress.Complete(activeChapterId);
                activeChapterId = null;
                session = null;
            }
            return result;
        }
    }
}
