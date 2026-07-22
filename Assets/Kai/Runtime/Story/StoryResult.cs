namespace LakeSafe.Kai
{
    public readonly struct StoryResult
    {
        public StoryResult(bool wasCorrect, string feedback, bool beatAdvanced, bool chapterCompleted, StoryChoice acceptedChoice)
        {
            WasCorrect = wasCorrect;
            Feedback = feedback;
            BeatAdvanced = beatAdvanced;
            ChapterCompleted = chapterCompleted;
            AcceptedChoice = acceptedChoice;
        }

        public bool WasCorrect { get; }
        public string Feedback { get; }
        public bool BeatAdvanced { get; }
        public bool ChapterCompleted { get; }
        public StoryChoice AcceptedChoice { get; }
    }
}
