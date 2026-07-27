using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LakeSafe.Kai
{
    public sealed class BadgeScreen : MonoBehaviour
    {
        [SerializeField] private GameObject content;
        [SerializeField] private PlayerController player;
        [SerializeField] private EndingPresentationCatalog catalog;
        [SerializeField] private Image hero;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text nameplate;
        [SerializeField] private TMP_Text line;
        [SerializeField] private GameObject recapPanel;
        [SerializeField] private TMP_Text recap;
        [SerializeField] private TMP_Text recapToggleLabel;
        [SerializeField] private CanvasGroupFade fade;

        public EndingPresentationCatalog.Entry CurrentPresentation { get; private set; }

        public void Configure(
            GameObject badgeContent,
            PlayerController playerController,
            EndingPresentationCatalog presentationCatalog,
            Image heroImage,
            TMP_Text titleText,
            TMP_Text nameplateText,
            TMP_Text lineText,
            GameObject recapPanelObject,
            TMP_Text recapText,
            TMP_Text recapToggleText,
            CanvasGroupFade canvasGroupFade)
        {
            content = badgeContent != null
                ? badgeContent
                : throw new ArgumentNullException(nameof(badgeContent));
            player = playerController != null
                ? playerController
                : throw new ArgumentNullException(nameof(playerController));
            catalog = presentationCatalog != null
                ? presentationCatalog
                : throw new ArgumentNullException(nameof(presentationCatalog));
            hero = heroImage != null
                ? heroImage
                : throw new ArgumentNullException(nameof(heroImage));
            title = titleText != null
                ? titleText
                : throw new ArgumentNullException(nameof(titleText));
            nameplate = nameplateText != null
                ? nameplateText
                : throw new ArgumentNullException(nameof(nameplateText));
            line = lineText != null
                ? lineText
                : throw new ArgumentNullException(nameof(lineText));
            recapPanel = recapPanelObject != null
                ? recapPanelObject
                : throw new ArgumentNullException(nameof(recapPanelObject));
            recap = recapText != null
                ? recapText
                : throw new ArgumentNullException(nameof(recapText));
            recapToggleLabel = recapToggleText != null
                ? recapToggleText
                : throw new ArgumentNullException(nameof(recapToggleText));
            fade = canvasGroupFade != null
                ? canvasGroupFade
                : throw new ArgumentNullException(nameof(canvasGroupFade));

            recapPanel.SetActive(false);
            recapToggleLabel.text = "What Kai learned";
            content.SetActive(false);
        }

        public void Show(CampaignEnding ending)
        {
            if (ending == null) throw new ArgumentNullException(nameof(ending));

            CurrentPresentation = catalog.Get(ending.Outcome);
            hero.sprite = CurrentPresentation.Hero;
            title.text = CurrentPresentation.Title;
            title.color = CurrentPresentation.Accent;
            nameplate.text = "KAI";
            line.text = CurrentPresentation.Line;
            recap.text = string.Join(
                "\n",
                ending.Choices.Select(choice => $"- {choice.Label}: {choice.Feedback}"));
            recapPanel.SetActive(false);
            recapToggleLabel.text = "What Kai learned";
            content.SetActive(true);
            fade.Show();
            player.SetControlsEnabled(false);
        }

        public void ToggleRecap()
        {
            var expanded = !recapPanel.activeSelf;
            recapPanel.SetActive(expanded);
            recapToggleLabel.text = expanded
                ? "Hide what Kai learned"
                : "What Kai learned";
        }

        public void Dismiss()
        {
            if (content != null) content.SetActive(false);
            if (recapPanel != null) recapPanel.SetActive(false);
            if (recapToggleLabel != null) recapToggleLabel.text = "What Kai learned";
            if (player != null) player.SetControlsEnabled(true);
        }
    }
}
