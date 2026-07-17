using TMPro;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class DialoguePanel : MonoBehaviour
    {
        [SerializeField] private StoryDirector director;
        [SerializeField] private TMP_Text caption;
        [SerializeField] private AudioSource narration;

        private void OnEnable()
        {
            if (director == null) return;
            director.BeatPresented += Present;
            director.FeedbackPresented += PresentFeedback;
        }

        private void OnDisable()
        {
            if (director == null) return;
            director.BeatPresented -= Present;
            director.FeedbackPresented -= PresentFeedback;
        }

        public void Configure(StoryDirector storyDirector, TMP_Text captionText, AudioSource narrationSource = null)
        {
            director = storyDirector;
            caption = captionText;
            narration = narrationSource;
        }

        public void Present(StoryBeat beat)
        {
            if (caption != null) caption.text = beat.Prompt;
        }

        public void PresentFeedback(string feedback)
        {
            if (caption != null) caption.text = feedback;
        }

        public void ReplayNarration()
        {
            if (narration != null && narration.clip != null) narration.Play();
        }
    }
}
