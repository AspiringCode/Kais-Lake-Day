using System.Linq;
using LakeSafe.Kai.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LakeSafe.Kai.Tests
{
    public sealed class KaiProjectBootstrapTests
    {
        [Test]
        public void GenerateIsIdempotentAndCreatesTheThreeChapterGraybox()
        {
            KaiProjectBootstrap.Generate();
            KaiProjectBootstrap.Generate();

            var assets = AssetDatabase.FindAssets("t:StoryChapterAsset", new[] { "Assets/Kai/Content" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<StoryChapterAsset>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToArray();
            Assert.That(assets.Select(asset => asset.ChapterId), Is.EquivalentTo(new[] { "ready-to-go", "eyes-up", "help-safely" }));

            var scene = EditorSceneManager.OpenScene(KaiProjectBootstrap.ScenePath);
            Assert.That(scene.GetRootGameObjects().Select(root => root.name), Does.Contain("World"));
            Assert.That(scene.GetRootGameObjects().Select(root => root.name), Does.Contain("Player"));
            Assert.That(scene.GetRootGameObjects().Select(root => root.name), Does.Contain("Story"));
            Assert.That(scene.GetRootGameObjects().Select(root => root.name), Does.Contain("UI"));
            Assert.That(Object.FindObjectsByType<InteractionZone>(FindObjectsSortMode.None), Has.Length.EqualTo(3));
            Assert.That(Object.FindFirstObjectByType<CameraFollow>(), Is.Not.Null);
        }
    }
}
