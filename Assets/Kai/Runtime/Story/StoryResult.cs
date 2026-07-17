namespace LakeSafe.Kai
{
    public readonly struct StoryResult
    {
        public StoryResult(bool wasCorrect, string feedback, bool beatAdvanced, bool chapterCompleted)
        {
            WasCorrect = wasCorrect;
            Feedback = feedback;
            BeatAdvanced = beatAdvanced;
            ChapterCompleted = chapterCompleted;
        }

        public bool WasCorrect { get; }
        public string Feedback { get; }
        public bool BeatAdvanced { get; }
        public bool ChapterCompleted { get; }
    }
}
