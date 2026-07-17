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
        public event Action<string> ChapterCompleted;
        public event Action CampaignCompleted;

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
            if (result.ChapterCompleted)
            {
                ChapterCompleted?.Invoke(activeChapter);
                if (coordinator.AllComplete) CampaignCompleted?.Invoke();
            }
            else if (result.WasCorrect)
            {
                BeatPresented?.Invoke(coordinator.ActiveBeat);
            }
        }

        private void EnsureCoordinator()
        {
            if (coordinator != null) return;
            if (chapters == null || chapters.Length == 0) throw new InvalidOperationException("Story chapters are not configured.");
            coordinator = new StoryCoordinator(chapters.Select(asset => asset.ToDefinition()));
        }
    }
}
