using UnityEngine;

namespace LakeSafe.Kai
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class InteractionZone : MonoBehaviour
    {
        [SerializeField] private StoryDirector director;
        [SerializeField] private string chapterId;
        private bool playerInRange;

        public void Configure(StoryDirector storyDirector, string id)
        {
            director = storyDirector;
            chapterId = id;
        }

        public bool TryInteract()
        {
            if (!playerInRange || director == null) return false;
            director.Begin(chapterId);
            return true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player == null) return;
            playerInRange = true;
            player.InteractionRequested += HandleInteraction;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player == null) return;
            playerInRange = false;
            player.InteractionRequested -= HandleInteraction;
        }

        private void HandleInteraction() => TryInteract();
    }
}
