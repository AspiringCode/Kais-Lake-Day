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
    }
}
