using System;
using System.Linq;
using TMPro;
using UnityEngine;

namespace LakeSafe.Kai
{
    public sealed class BadgeScreen : MonoBehaviour
    {
        [SerializeField] private GameObject content;
        [SerializeField] private PlayerController player;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text summary;
        [SerializeField] private TMP_Text recap;

        public void Configure(
            GameObject badgeContent,
            PlayerController playerController,
            TMP_Text titleText,
            TMP_Text summaryText,
            TMP_Text recapText)
        {
            content = badgeContent != null
                ? badgeContent
                : throw new ArgumentNullException(nameof(badgeContent));
            player = playerController != null
                ? playerController
                : throw new ArgumentNullException(nameof(playerController));
            title = titleText != null
                ? titleText
                : throw new ArgumentNullException(nameof(titleText));
            summary = summaryText != null
                ? summaryText
                : throw new ArgumentNullException(nameof(summaryText));
            recap = recapText != null
                ? recapText
                : throw new ArgumentNullException(nameof(recapText));
            content.SetActive(false);
        }

        public void Show(CampaignEnding ending)
        {
            if (ending == null) throw new ArgumentNullException(nameof(ending));

            title.text = ending.Title;
            summary.text = ending.Summary;
            recap.text = "Kai's Lake Day\n" + string.Join(
                "\n",
                ending.Choices.Select(choice => $"- {choice.Label}: {choice.Feedback}"));
            content.SetActive(true);
            player.SetControlsEnabled(false);
        }

        public void Dismiss()
        {
            if (content != null) content.SetActive(false);
            if (player != null) player.SetControlsEnabled(true);
        }
    }
}
