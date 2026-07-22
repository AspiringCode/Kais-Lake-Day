using System;
using System.Linq;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class StoryDirector : MonoBehaviour
    {
        [SerializeField] private StoryChapterAsset[] chapters;
        private StoryCoordinator coordinator;

        public event Action<StoryBeat> BeatPresented;
        public event Action<string> FeedbackPresented;
        public event Action<StoryResult> ChoiceResolved;
        public event Action<string> ChapterCompleted;
        public event Action CampaignCompleted;

        public bool HasActiveChapter
        {
            get
            {
                EnsureCoordinator();
                return coordinator.HasActiveChapter;
            }
        }

        public string ActiveChapterId
        {
            get
            {
                EnsureCoordinator();
                return coordinator.ActiveChapterId;
            }
        }

        public bool IsComplete(string chapterId)
        {
            EnsureCoordinator();
            return coordinator.IsComplete(chapterId);
        }

        public void Configure(StoryChapterAsset[] assets)
        {
            chapters = assets;
            coordinator = null;
        }

        private void Awake()
        {
            if (chapters != null && chapters.Length > 0) EnsureCoordinator();
        }

        public void Begin(string chapterId)
        {
            EnsureCoordinator();
            coordinator.Begin(chapterId);
            if (coordinator.HasActiveChapter) BeatPresented?.Invoke(coordinator.ActiveBeat);
        }

        public void Submit(string choiceId)
        {
            EnsureCoordinator();
            var activeChapter = coordinator.ActiveChapterId;
            var result = coordinator.Submit(choiceId);
            FeedbackPresented?.Invoke(result.Feedback);
            ChoiceResolved?.Invoke(result);
            if (result.ChapterCompleted)
            {
                ChapterCompleted?.Invoke(activeChapter);
                if (coordinator.AllComplete) CampaignCompleted?.Invoke();
            }
        }

        public void Continue()
        {
            EnsureCoordinator();
            if (coordinator.HasActiveChapter) BeatPresented?.Invoke(coordinator.ActiveBeat);
        }

        public CampaignEnding ResolveEnding()
        {
            EnsureCoordinator();
            return coordinator.ResolveEnding();
        }

        private void EnsureCoordinator()
        {
            if (coordinator != null) return;
            if (chapters == null || chapters.Length == 0) throw new InvalidOperationException("Story chapters are not configured.");
            coordinator = new StoryCoordinator(chapters.Select(asset => asset.ToDefinition()));
        }
    }
}
