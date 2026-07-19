using System;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class BadgeScreen : MonoBehaviour
    {
        [SerializeField] private GameObject content;
        [SerializeField] private PlayerController player;

        public void Configure(GameObject badgeContent, PlayerController playerController)
        {
            content = badgeContent != null
                ? badgeContent
                : throw new ArgumentNullException(nameof(badgeContent));
            player = playerController != null
                ? playerController
                : throw new ArgumentNullException(nameof(playerController));
            content.SetActive(false);
        }

        public void Show()
        {
            if (content != null) content.SetActive(true);
            if (player != null) player.SetControlsEnabled(false);
        }

        public void Dismiss()
        {
            if (content != null) content.SetActive(false);
            if (player != null) player.SetControlsEnabled(true);
        }
    }
}
