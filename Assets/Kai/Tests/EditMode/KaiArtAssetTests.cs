using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiArtAssetTests
    {
        public const string EnvironmentTexturePath =
            "Assets/Kai/Art/ThirdParty/RetroPixelArt/Environment.png";
        public const string KaiReferenceTexturePath =
            "Assets/Kai/Art/Original/Kai/KaiReference.png";
        public const string KaiExplorationTexturePath =
            "Assets/Kai/Art/Original/Kai/KaiExploration.png";
        public const string ReadyToGoTexturePath =
            "Assets/Kai/Art/Original/Landmarks/ReadyToGo.png";
        public const string EyesUpTexturePath =
            "Assets/Kai/Art/Original/Landmarks/EyesUp.png";
        public const string HelpSafelyTexturePath =
            "Assets/Kai/Art/Original/Landmarks/HelpSafely.png";

        private static readonly string[] ApprovedOriginalArtPaths =
        {
            KaiReferenceTexturePath,
            KaiExplorationTexturePath,
            ReadyToGoTexturePath,
            EyesUpTexturePath,
            HelpSafelyTexturePath
        };

        private static readonly string[] ExplorationSliceNames =
        {
            "DownIdle", "DownWalk1", "DownWalk2",
            "UpIdle", "UpWalk1", "UpWalk2",
            "LeftIdle", "LeftWalk1", "LeftWalk2",
            "RightIdle", "RightWalk1", "RightWalk2"
        };

        [Test]
        public void EnvironmentPackHasProvenanceAndPixelPerfectImportSettings()
        {
            Assert.That(File.Exists(EnvironmentTexturePath), Is.True);
            Assert.That(
                File.Exists("Assets/Kai/Art/ThirdParty/RetroPixelArt/PROVENANCE.md"),
                Is.True);

            var importer = AssetImporter.GetAtPath(EnvironmentTexturePath) as TextureImporter;
            Assert.That(importer, Is.Not.Null);
            Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite));
            Assert.That(importer.spriteImportMode, Is.EqualTo(SpriteImportMode.Multiple));
            Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(16f));
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point));
            Assert.That(importer.mipmapEnabled, Is.False);
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));

            var names = AssetDatabase.LoadAllAssetsAtPath(EnvironmentTexturePath)
                .OfType<Sprite>()
                .Select(sprite => sprite.name);
            Assert.That(names, Is.SupersetOf(new[]
            {
                "Ground", "Path", "Water", "Tree", "Rock", "LowDecoration"
            }));
        }

        [Test]
        public void ApprovedOriginalArtSetContainsAllFiveFiles()
        {
            foreach (var path in ApprovedOriginalArtPaths)
            {
                Assert.That(File.Exists(path), Is.True, $"Missing approved art asset: {path}");
            }
        }

        [Test]
        public void KaiExplorationUsesApprovedPixelImportSettingsAndExactSlices()
        {
            AssertPixelImportSettings(
                KaiExplorationTexturePath,
                SpriteImportMode.Multiple);

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(
                KaiExplorationTexturePath);
            Assert.That(texture, Is.Not.Null);
            Assert.That(texture.width, Is.EqualTo(96));
            Assert.That(texture.height, Is.EqualTo(128));

            var sprites = AssetDatabase.LoadAllAssetsAtPath(KaiExplorationTexturePath)
                .OfType<Sprite>()
                .ToDictionary(sprite => sprite.name);

            Assert.That(sprites, Has.Count.EqualTo(ExplorationSliceNames.Length));
            Assert.That(sprites.Keys, Is.EquivalentTo(ExplorationSliceNames));

            AssertSpriteRect(sprites, "DownIdle", 0f, 96f);
            AssertSpriteRect(sprites, "DownWalk1", 32f, 96f);
            AssertSpriteRect(sprites, "DownWalk2", 64f, 96f);
            AssertSpriteRect(sprites, "UpIdle", 0f, 64f);
            AssertSpriteRect(sprites, "UpWalk1", 32f, 64f);
            AssertSpriteRect(sprites, "UpWalk2", 64f, 64f);
            AssertSpriteRect(sprites, "LeftIdle", 0f, 32f);
            AssertSpriteRect(sprites, "LeftWalk1", 32f, 32f);
            AssertSpriteRect(sprites, "LeftWalk2", 64f, 32f);
            AssertSpriteRect(sprites, "RightIdle", 0f, 0f);
            AssertSpriteRect(sprites, "RightWalk1", 32f, 0f);
            AssertSpriteRect(sprites, "RightWalk2", 64f, 0f);
        }

        [TestCase(ReadyToGoTexturePath)]
        [TestCase(EyesUpTexturePath)]
        [TestCase(HelpSafelyTexturePath)]
        public void LandmarkUsesApprovedPixelImportSettings(string texturePath)
        {
            AssertPixelImportSettings(texturePath, SpriteImportMode.Single);

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            Assert.That(texture, Is.Not.Null);
            Assert.That(texture.width, Is.EqualTo(64));
            Assert.That(texture.height, Is.EqualTo(64));
        }

        private static void AssertSpriteRect(
            IReadOnlyDictionary<string, Sprite> sprites,
            string name,
            float x,
            float y)
        {
            Assert.That(sprites, Does.ContainKey(name));
            Assert.That(
                sprites[name].rect,
                Is.EqualTo(new Rect(x, y, 32f, 32f)),
                $"Unexpected sprite rect for {name}");
        }

        private static void AssertPixelImportSettings(
            string texturePath,
            SpriteImportMode importMode)
        {
            var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            Assert.That(importer, Is.Not.Null, $"Missing texture importer: {texturePath}");
            Assert.That(importer.textureType, Is.EqualTo(TextureImporterType.Sprite));
            Assert.That(importer.spriteImportMode, Is.EqualTo(importMode));
            Assert.That(importer.spritePixelsPerUnit, Is.EqualTo(16f));
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point));
            Assert.That(importer.mipmapEnabled, Is.False);
            Assert.That(
                importer.textureCompression,
                Is.EqualTo(TextureImporterCompression.Uncompressed));
        }
    }
}
