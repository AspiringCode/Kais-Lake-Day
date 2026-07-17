using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class BadgeScreen : MonoBehaviour
    {
        [SerializeField] private StoryDirector director;
        [SerializeField] private GameObject content;
        private void OnEnable() { if (director != null) director.CampaignCompleted += Show; }
        private void OnDisable() { if (director != null) director.CampaignCompleted -= Show; }
        public void Configure(StoryDirector storyDirector, GameObject badgeContent) { director = storyDirector; content = badgeContent; if (content != null) content.SetActive(false); }
        public void Show() { if (content != null) content.SetActive(true); }
    }
}
