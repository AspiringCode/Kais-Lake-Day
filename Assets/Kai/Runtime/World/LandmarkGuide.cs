using System;
using System.Collections.Generic;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class LandmarkGuide : MonoBehaviour
    {
        private static readonly Dictionary<string, string> Reminders =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "ready-to-go", "Let's check our life jacket at the dock first." },
                { "eyes-up", "Let's visit the water-watcher picnic area next." },
                { "help-safely", "Let's visit the rescue-ring station next." }
            };

        [SerializeField] private StoryDirector director;
        [SerializeField] private string[] chapterOrder;
        [SerializeField] private LandmarkView[] landmarkViews;
        private LandmarkSequence sequence;

        public event Action<Transform> LessonOpening;
        public event Action<string, Transform> ReminderRequested;

        public void Configure(StoryDirector storyDirector, string[] order, LandmarkView[] views)
        {
            if (storyDirector == null) throw new ArgumentNullException(nameof(storyDirector));
            if (order == null) throw new ArgumentNullException(nameof(order));
            foreach (var chapterId in order)
            {
                if (!Reminders.ContainsKey(chapterId))
                {
                    throw new ArgumentException("The chapter does not have approved reminder copy.", nameof(order));
                }
            }

            if (director != null) director.ChapterCompleted -= HandleChapterCompleted;
            director = storyDirector;
            chapterOrder = order;
            landmarkViews = views ?? Array.Empty<LandmarkView>();
            sequence = new LandmarkSequence(chapterOrder);
            director.ChapterCompleted += HandleChapterCompleted;
            RefreshViews();
        }

        public bool TryInteract(string chapterId, Transform anchor)
        {
            if (sequence == null || director == null)
            {
                throw new InvalidOperationException("Landmark guide is not configured.");
            }

            var status = sequence.GetStatus(chapterId);
            if (status == LandmarkStatus.Waiting)
            {
                ReminderRequested?.Invoke(ReminderFor(sequence.NextChapterId), anchor);
                return false;
            }

            if (status == LandmarkStatus.Complete)
            {
                ReminderRequested?.Invoke("This lake-safety lesson is complete.", anchor);
                return false;
            }

            LessonOpening?.Invoke(anchor);
            director.Begin(chapterId);
            return true;
        }

        private static string ReminderFor(string chapterId) => Reminders[chapterId];

        private void HandleChapterCompleted(string chapterId)
        {
            sequence.Complete(chapterId);
            RefreshViews();
        }

        private void RefreshViews()
        {
            foreach (var view in landmarkViews)
            {
                if (view != null) view.SetStatus(sequence.GetStatus(view.ChapterId));
            }
        }

        private void OnEnable()
        {
            if (sequence != null || director == null || chapterOrder == null || chapterOrder.Length == 0) return;
            Configure(director, chapterOrder, landmarkViews);
        }

        private void OnDestroy()
        {
            if (director != null) director.ChapterCompleted -= HandleChapterCompleted;
        }
    }
}
