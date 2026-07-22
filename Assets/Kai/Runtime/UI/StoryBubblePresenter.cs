using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LakeSafe.Kai
{
    public sealed class StoryBubblePresenter : MonoBehaviour
    {
        [SerializeField] private StoryDirector director;
        [SerializeField] private LandmarkGuide guide;
        [SerializeField] private PlayerController player;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Canvas canvas;
        [SerializeField] private RectTransform bubble;
        [SerializeField] private DialoguePanel dialogue;
        [SerializeField] private ChoicePanel choices;
        [SerializeField] private Button actionButton;
        [SerializeField] private TMP_Text actionLabel;
        [SerializeField] private BadgeScreen badge;
        [SerializeField] private float verticalOffset = 120f;
        [SerializeField, Min(0f)] private float margin = 20f;

        private Transform anchor;
        private StoryResult lastResult;
        private bool campaignCompleted;
        private bool showingReminder;
        private bool subscribed;

        public void Configure(
            StoryDirector storyDirector,
            LandmarkGuide landmarkGuide,
            PlayerController playerController,
            Camera camera,
            Canvas storyCanvas,
            RectTransform bubbleRoot,
            DialoguePanel dialoguePanel,
            ChoicePanel choicePanel,
            Button feedbackAction,
            TMP_Text feedbackActionLabel,
            BadgeScreen badgeScreen)
        {
            if (storyDirector == null) throw new ArgumentNullException(nameof(storyDirector));
            if (landmarkGuide == null) throw new ArgumentNullException(nameof(landmarkGuide));
            if (playerController == null) throw new ArgumentNullException(nameof(playerController));
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (storyCanvas == null) throw new ArgumentNullException(nameof(storyCanvas));
            if (bubbleRoot == null) throw new ArgumentNullException(nameof(bubbleRoot));
            if (dialoguePanel == null) throw new ArgumentNullException(nameof(dialoguePanel));
            if (choicePanel == null) throw new ArgumentNullException(nameof(choicePanel));
            if (feedbackAction == null) throw new ArgumentNullException(nameof(feedbackAction));
            if (feedbackActionLabel == null) throw new ArgumentNullException(nameof(feedbackActionLabel));
            if (badgeScreen == null) throw new ArgumentNullException(nameof(badgeScreen));

            Unsubscribe();
            director = storyDirector;
            guide = landmarkGuide;
            player = playerController;
            worldCamera = camera;
            canvas = storyCanvas;
            bubble = bubbleRoot;
            dialogue = dialoguePanel;
            choices = choicePanel;
            actionButton = feedbackAction;
            actionLabel = feedbackActionLabel;
            badge = badgeScreen;
            if (isActiveAndEnabled) Subscribe();
        }

        public void ActivateAction()
        {
            if (showingReminder)
            {
                CloseBubble(true);
                return;
            }

            if (!lastResult.ChapterCompleted)
            {
                director.Continue();
                return;
            }

            CloseBubble(!campaignCompleted);
            if (campaignCompleted) badge.Show(director.ResolveEnding());
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (subscribed || director == null || guide == null || actionButton == null) return;
            guide.LessonOpening += HandleLessonOpening;
            guide.ReminderRequested += HandleReminderRequested;
            director.BeatPresented += HandleBeatPresented;
            director.ChoiceResolved += HandleChoiceResolved;
            director.CampaignCompleted += HandleCampaignCompleted;
            actionButton.onClick.AddListener(ActivateAction);
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed) return;
            if (guide != null)
            {
                guide.LessonOpening -= HandleLessonOpening;
                guide.ReminderRequested -= HandleReminderRequested;
            }

            if (director != null)
            {
                director.BeatPresented -= HandleBeatPresented;
                director.ChoiceResolved -= HandleChoiceResolved;
                director.CampaignCompleted -= HandleCampaignCompleted;
            }

            if (actionButton != null) actionButton.onClick.RemoveListener(ActivateAction);
            subscribed = false;
        }

        private void HandleLessonOpening(Transform value)
        {
            anchor = value;
            showingReminder = false;
            campaignCompleted = false;
            bubble.gameObject.SetActive(true);
            player.SetControlsEnabled(false);
        }

        private void HandleBeatPresented(StoryBeat beat)
        {
            lastResult = default;
            showingReminder = false;
            actionButton.gameObject.SetActive(false);
            choices.SetVisible(true);
        }

        private void HandleChoiceResolved(StoryResult result)
        {
            lastResult = result;
            choices.SetVisible(false);
            actionLabel.text = result.ChapterCompleted || result.WasCorrect ? "Continue" : "Try Again";
            actionButton.gameObject.SetActive(true);
        }

        private void HandleCampaignCompleted()
        {
            campaignCompleted = true;
        }

        private void HandleReminderRequested(string copy, Transform value)
        {
            anchor = value;
            showingReminder = true;
            lastResult = default;
            dialogue.PresentFeedback(copy);
            choices.Clear();
            choices.SetVisible(false);
            actionLabel.text = "Continue";
            actionButton.gameObject.SetActive(true);
            bubble.gameObject.SetActive(true);
            player.SetControlsEnabled(false);
        }

        private void CloseBubble(bool unlock)
        {
            choices.Clear();
            choices.SetVisible(false);
            actionButton.gameObject.SetActive(false);
            bubble.gameObject.SetActive(false);
            anchor = null;
            showingReminder = false;
            if (unlock) player.SetControlsEnabled(true);
        }

        private void LateUpdate()
        {
            if (anchor == null || bubble == null || !bubble.gameObject.activeInHierarchy) return;
            var canvasRect = canvas.transform as RectTransform;
            if (canvasRect == null) return;

            var screenPoint = worldCamera.WorldToScreenPoint(anchor.position);
            var eventCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    screenPoint,
                    eventCamera,
                    out var localPoint))
            {
                return;
            }

            var desiredCenter = localPoint + Vector2.up * verticalOffset;
            bubble.anchoredPosition = ScreenSpaceClamp.Clamp(
                desiredCenter,
                bubble.rect.size,
                canvasRect.rect.size,
                margin);
        }
    }
}
