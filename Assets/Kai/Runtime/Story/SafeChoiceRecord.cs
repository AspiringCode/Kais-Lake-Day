using System;

namespace LakeSafe.Kai
{
    public sealed class SafeChoiceRecord
    {
        public SafeChoiceRecord(string chapterId, string beatId, StoryChoice choice)
        {
            if (choice == null) throw new ArgumentNullException(nameof(choice));
            if (!choice.IsCorrect)
                throw new ArgumentException("Only safe choices can be recorded.", nameof(choice));

            ChapterId = StoryChoice.RequireText(chapterId, nameof(chapterId));
            BeatId = StoryChoice.RequireText(beatId, nameof(beatId));
            ChoiceId = StoryChoice.RequireText(choice.Id, nameof(choice));
            Label = StoryChoice.RequireText(choice.Label, nameof(choice));
            Feedback = StoryChoice.RequireText(choice.Feedback, nameof(choice));
            EndingTheme = choice.EndingTheme;
        }

        public string ChapterId { get; }
        public string BeatId { get; }
        public string ChoiceId { get; }
        public string Label { get; }
        public string Feedback { get; }
        public EndingTheme EndingTheme { get; }
    }
}
