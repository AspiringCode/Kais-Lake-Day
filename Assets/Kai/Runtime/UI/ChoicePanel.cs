using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LakeSafe.Kai
{
    public sealed class ChoicePanel : MonoBehaviour
    {
        [SerializeField] private StoryDirector director;
        [SerializeField] private Button buttonPrefab;
        [SerializeField] private Transform container;
        private readonly List<Button> buttons = new List<Button>();

        private void OnEnable() { if (director != null) director.BeatPresented += Present; }
        private void OnDisable() { if (director != null) director.BeatPresented -= Present; }

        public void Configure(StoryDirector storyDirector, Button prefab, Transform parent)
        {
            director = storyDirector;
            buttonPrefab = prefab;
            container = parent;
        }

        public void Present(StoryBeat beat)
        {
            foreach (var button in buttons) Destroy(button.gameObject);
            buttons.Clear();
            if (buttonPrefab == null || container == null) return;
            foreach (var choice in beat.Choices)
            {
                var id = choice.Id;
                var button = Instantiate(buttonPrefab, container);
                var label = button.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = choice.Label;
                button.onClick.AddListener(() => director.Submit(id));
                buttons.Add(button);
            }
        }
    }
}
