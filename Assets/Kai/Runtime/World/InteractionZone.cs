using UnityEngine;

namespace LakeSafe.Kai
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class InteractionZone : MonoBehaviour
    {
        [SerializeField] private LandmarkGuide guide;
        [SerializeField] private string chapterId;
        [SerializeField] private Transform anchor;
        [SerializeField] private GameObject prompt;
        private bool playerInRange;

        public void Configure(LandmarkGuide landmarkGuide, string id, Transform interactionAnchor, GameObject interactionPrompt)
        {
            guide = landmarkGuide;
            chapterId = id;
            anchor = interactionAnchor;
            prompt = interactionPrompt;
            if (prompt != null) prompt.SetActive(false);
        }

        // KaiProjectBootstrap will supply the guide during Task 7 scene reconciliation.
        public void Configure(StoryDirector unusedDirector, string id)
        {
            chapterId = id;
        }

        public bool TryInteract()
        {
            if (!playerInRange || guide == null) return false;
            return guide.TryInteract(chapterId, anchor != null ? anchor : transform);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player == null) return;
            playerInRange = true;
            if (prompt != null) prompt.SetActive(true);
            player.InteractionRequested += HandleInteraction;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player == null) return;
            playerInRange = false;
            if (prompt != null) prompt.SetActive(false);
            player.InteractionRequested -= HandleInteraction;
        }

        private void HandleInteraction() => TryInteract();
    }
}
