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
        public void GenerateReconcilesTheExpandedGuidedWorldAndPreservesUnrelatedRoots()
        {
            KaiProjectBootstrap.Generate();

            var generatedScene = EditorSceneManager.OpenScene(KaiProjectBootstrap.ScenePath);
            var customRoot = new GameObject("Custom Root");
            EditorSceneManager.MoveGameObjectToScene(customRoot, generatedScene);
            EditorSceneManager.SaveScene(generatedScene);

            KaiProjectBootstrap.Generate();

            var assets = AssetDatabase.FindAssets("t:StoryChapterAsset", new[] { "Assets/Kai/Content" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<StoryChapterAsset>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToArray();
            Assert.That(assets.Select(asset => asset.ChapterId), Is.EquivalentTo(new[] { "ready-to-go", "eyes-up", "help-safely" }));

            var scene = EditorSceneManager.OpenScene(KaiProjectBootstrap.ScenePath);
            var roots = scene.GetRootGameObjects();
            Assert.That(roots.Count(root => root.name == "World"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "Player"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "Story"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "UI"), Is.EqualTo(1));
            Assert.That(roots.Count(root => root.name == "EventSystem"), Is.EqualTo(1));
            Assert.That(roots.Any(root => root.name == "Custom Root"), Is.True);
            foreach (var root in scene.GetRootGameObjects().Where(root => root.name == "Custom Root"))
            {
                Object.DestroyImmediate(root);
            }
            EditorSceneManager.SaveScene(scene);

            var grass = GameObject.Find("World/Ground/Grass");
            Assert.That(grass, Is.Not.Null);
            Assert.That(grass.transform.localScale, Is.EqualTo(new Vector3(44f, 28f, 1f)));
            Assert.That(GameObject.Find("Player").transform.position, Is.EqualTo(new Vector3(-17f, -7f, 0f)));

            var follow = Object.FindFirstObjectByType<CameraFollow>();
            Assert.That(follow.UsesBounds, Is.True);
            Assert.That(follow.WorldBounds, Is.EqualTo(KaiProjectBootstrap.WorldBounds));
            Assert.That(follow.GetComponent<Camera>().orthographicSize, Is.EqualTo(6f));

            Assert.That(Object.FindObjectsByType<LandmarkGuide>(FindObjectsSortMode.None), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<LandmarkView>(FindObjectsSortMode.None), Has.Length.EqualTo(3));
            Assert.That(Object.FindObjectsByType<InteractionZone>(FindObjectsSortMode.None), Has.Length.EqualTo(3));
            Assert.That(GameObject.Find("World/Colliders/Boundary Left"), Is.Not.Null);
            Assert.That(GameObject.Find("World/Colliders/Boundary Right"), Is.Not.Null);
            Assert.That(GameObject.Find("World/Colliders/Boundary Top"), Is.Not.Null);
            Assert.That(GameObject.Find("World/Colliders/Boundary Bottom"), Is.Not.Null);
            Assert.That(GameObject.Find("World/Colliders/Shoreline"), Is.Not.Null);

            var chapterIds = new[] { "ready-to-go", "eyes-up", "help-safely" };
            var requiredChildren = new[]
            {
                "Visual", "Glow", "Complete Check", "Lesson Anchor", "Interaction Prompt", "Interaction Zone"
            };
            for (var index = 0; index < chapterIds.Length; index++)
            {
                var landmark = GameObject.Find($"World/Landmarks/{chapterIds[index]}");
                Assert.That(landmark, Is.Not.Null, $"Missing landmark {chapterIds[index]}.");
                Assert.That(landmark.transform.position, Is.EqualTo((Vector3)KaiProjectBootstrap.LandmarkPositions[index]));
                foreach (var childName in requiredChildren)
                {
                    Assert.That(landmark.transform.Find(childName), Is.Not.Null, $"{chapterIds[index]} is missing {childName}.");
                }

                Assert.That(
                    landmark.GetComponentsInChildren<Renderer>(true).Any(renderer => renderer.enabled),
                    Is.True,
                    $"{chapterIds[index]} must have a visible renderer.");
            }

        }
    }
}
