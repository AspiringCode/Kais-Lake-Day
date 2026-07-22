using System;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class StoryChapterAssetTests
    {
        [Test]
        public void AssetConvertsInspectorDataToValidatedDefinition()
        {
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            asset.Configure("help", "Help Safely", new[]
            {
                new StoryChapterAsset.BeatData("call", "What first?", new[]
                {
                    new StoryChapterAsset.ChoiceData("call-help", "Call for help", true, "Good.", EndingTheme.Prepared),
                    new StoryChapterAsset.ChoiceData("jump", "Jump in", false, "Stay ashore.", EndingTheme.None)
                })
            });

            var chapter = asset.ToDefinition();

            Assert.That(chapter.Id, Is.EqualTo("help"));
            Assert.That(chapter.Beats[0].Choices[0].Id, Is.EqualTo("call-help"));
            UnityEngine.Object.DestroyImmediate(asset);
        }

        [Test]
        public void InvalidAssetDataSurfacesDomainValidation()
        {
            var asset = ScriptableObject.CreateInstance<StoryChapterAsset>();
            asset.Configure("", "Help", Array.Empty<StoryChapterAsset.BeatData>());
            Assert.Throws<ArgumentException>(() => asset.ToDefinition());
            UnityEngine.Object.DestroyImmediate(asset);
        }
    }
}
