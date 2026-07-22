using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class StoryDirectorPresentationTests
    {
        private readonly List<Object> createdObjects = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var createdObject in createdObjects)
            {
                Object.DestroyImmediate(createdObject);
            }
        }

        [Test]
        public void CorrectChoicePresentsFeedbackAndWaitsForContinueBeforeNextBeat()
        {
            var director = Director();
            var presentedBeatIds = new List<string>();
            var feedback = new List<string>();
            var results = new List<StoryResult>();
            director.BeatPresented += beat => presentedBeatIds.Add(beat.Id);
            director.FeedbackPresented += feedback.Add;
            director.ChoiceResolved += results.Add;

            director.Begin("help");
            director.Submit("call-help");

            Assert.That(presentedBeatIds, Is.EqualTo(new[] { "call" }));
            Assert.That(feedback, Is.EqualTo(new[] { "Help is coming." }));
            Assert.That(results.Single().WasCorrect, Is.True);

            director.Continue();

            Assert.That(presentedBeatIds, Is.EqualTo(new[] { "call", "throw" }));
        }

        [Test]
        public void IncorrectChoicePresentsSameBeatAgainAfterContinue()
        {
            var director = Director();
            var presentedBeatIds = new List<string>();
            director.BeatPresented += beat => presentedBeatIds.Add(beat.Id);

            director.Begin("help");
            director.Submit("jump-in");
            director.Continue();

            Assert.That(presentedBeatIds, Is.EqualTo(new[] { "call", "call" }));
        }

        [Test]
        public void FinalCorrectChoiceMarksChapterComplete()
        {
            var director = Director();

            director.Begin("help");
            Assert.That(director.HasActiveChapter, Is.True);
            Assert.That(director.ActiveChapterId, Is.EqualTo("help"));
            director.Submit("call-help");
            director.Continue();
            director.Submit("throw-ring");

            Assert.That(director.HasActiveChapter, Is.False);
            Assert.That(director.IsComplete("help"), Is.True);
        }

        private StoryDirector Director()
        {
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            asset.Configure("help", "Help Safely", new[]
            {
                new StoryChapterAsset.BeatData("call", "What first?", new[]
                {
                    new StoryChapterAsset.ChoiceData("call-help", "Call for help", true, "Help is coming.", EndingTheme.Prepared),
                    new StoryChapterAsset.ChoiceData("jump-in", "Jump in", false, "Stay on shore.", EndingTheme.None)
                }),
                new StoryChapterAsset.BeatData("throw", "What next?", new[]
                {
                    new StoryChapterAsset.ChoiceData("throw-ring", "Throw a ring", true, "Keep helping from shore.", EndingTheme.Prepared)
                })
            });
            createdObjects.Add(asset);

            var directorObject = new GameObject("Story Director");
            createdObjects.Add(directorObject);
            var director = directorObject.AddComponent<StoryDirector>();
            director.Configure(new[] { asset });
            return director;
        }
    }
}
