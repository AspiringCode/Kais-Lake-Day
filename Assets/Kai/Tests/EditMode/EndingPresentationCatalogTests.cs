using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class EndingPresentationCatalogTests
    {
        private readonly List<Texture2D> createdTextures = new List<Texture2D>();
        private EndingPresentationCatalog catalog;

        [SetUp]
        public void SetUp()
        {
            catalog = ScriptableObject.CreateInstance<EndingPresentationCatalog>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(catalog);
            foreach (var texture in createdTextures)
                UnityEngine.Object.DestroyImmediate(texture);
        }

        [Test]
        public void ConfigureValidEntriesResolvesEveryEndingOutcome()
        {
            var entries = ValidEntries();

            catalog.Configure(entries);

            foreach (var entry in entries)
                Assert.That(catalog.Get(entry.Outcome), Is.SameAs(entry));
            Assert.That(
                catalog.Get(EndingOutcome.LakeSafeChampion).Title,
                Is.EqualTo("LakeSafe Champion"));
        }

        [Test]
        public void ConfigureRejectsFewerThanFourEntries()
        {
            Assert.That(
                () => catalog.Configure(ValidEntries().Take(3)),
                Throws.ArgumentException.With.Message.Contains("exactly four"));
        }

        [Test]
        public void ConfigureRejectsMoreThanFourEntries()
        {
            var entries = ValidEntries();
            entries.Add(CreateEntry(EndingOutcome.PreparedProtector, "Extra"));

            Assert.That(
                () => catalog.Configure(entries),
                Throws.ArgumentException.With.Message.Contains("exactly four"));
        }

        [Test]
        public void ConfigureRejectsDuplicateOutcomesWhenChampionIsOmitted()
        {
            var entries = ValidEntries()
                .Where(entry => entry.Outcome != EndingOutcome.LakeSafeChampion)
                .ToList();
            entries.Add(CreateEntry(EndingOutcome.PreparedProtector, "Duplicate"));

            Assert.That(
                () => catalog.Configure(entries),
                Throws.ArgumentException.With.Message.Contains("complete and unique"));
        }

        [TestCase("title")]
        [TestCase("line")]
        [TestCase("description")]
        public void EntryRejectsBlankRequiredText(string field)
        {
            var hero = CreateSprite();
            var title = field == "title" ? "  " : "Title";
            var line = field == "line" ? "  " : "Line";
            var description = field == "description" ? "  " : "Description";

            Assert.That(
                () => new EndingPresentationCatalog.Entry(
                    EndingOutcome.PreparedProtector,
                    hero,
                    title,
                    line,
                    description,
                    Color.cyan),
                Throws.ArgumentException);
        }

        [Test]
        public void EntryRejectsNullHeroSprite()
        {
            Assert.That(
                () => new EndingPresentationCatalog.Entry(
                    EndingOutcome.PreparedProtector,
                    null,
                    "Title",
                    "Line",
                    "Description",
                    Color.cyan),
                Throws.ArgumentNullException);
        }

        private List<EndingPresentationCatalog.Entry> ValidEntries() => new List<EndingPresentationCatalog.Entry>
        {
            CreateEntry(EndingOutcome.PreparedProtector, "Prepared Protector"),
            CreateEntry(EndingOutcome.ThoughtfulLakeSteward, "Thoughtful Lake Steward"),
            CreateEntry(EndingOutcome.HelpfulTrailGuide, "Helpful Trail Guide"),
            CreateEntry(EndingOutcome.LakeSafeChampion, "LakeSafe Champion")
        };

        private EndingPresentationCatalog.Entry CreateEntry(EndingOutcome outcome, string title) =>
            new EndingPresentationCatalog.Entry(
                outcome,
                CreateSprite(),
                title,
                $"{title} line",
                $"{title} description",
                Color.cyan);

        private Sprite CreateSprite()
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            createdTextures.Add(texture);
            return Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), Vector2.one * 0.5f);
        }
    }
}
