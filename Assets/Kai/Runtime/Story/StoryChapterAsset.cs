using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LakeSafe.Kai
{
    [CreateAssetMenu(menuName = "LakeSafe/Kai/Story Chapter", fileName = "StoryChapter")]
    public sealed class StoryChapterAsset : ScriptableObject
    {
        [Serializable]
        public sealed class ChoiceData
        {
            [SerializeField] private string id;
            [SerializeField] private string label;
            [SerializeField] private bool isCorrect;
            [SerializeField, TextArea] private string feedback;
            [SerializeField] private EndingTheme endingTheme;

            public ChoiceData(string id, string label, bool isCorrect, string feedback, EndingTheme endingTheme)
            {
                this.id = id;
                this.label = label;
                this.isCorrect = isCorrect;
                this.feedback = feedback;
                this.endingTheme = endingTheme;
            }

            public StoryChoice ToDefinition() => new StoryChoice(id, label, isCorrect, feedback, endingTheme);
        }

        [Serializable]
        public sealed class BeatData
        {
            [SerializeField] private string id;
            [SerializeField, TextArea] private string prompt;
            [SerializeField] private ChoiceData[] choices;

            public BeatData(string id, string prompt, ChoiceData[] choices)
            {
                this.id = id;
                this.prompt = prompt;
                this.choices = choices;
            }

            public StoryBeat ToDefinition() => new StoryBeat(id, prompt, choices?.Select(choice => choice.ToDefinition()));
        }

        [SerializeField] private string chapterId;
        [SerializeField] private string chapterTitle;
        [SerializeField] private BeatData[] beats;

        public string ChapterId => chapterId;

        public void Configure(string id, string title, BeatData[] chapterBeats)
        {
            chapterId = id;
            chapterTitle = title;
            beats = chapterBeats;
        }

        public StoryChapter ToDefinition() =>
            new StoryChapter(chapterId, chapterTitle, beats?.Select(beat => beat.ToDefinition()));
    }
}
