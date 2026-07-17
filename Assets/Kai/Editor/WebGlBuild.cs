using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace LakeSafe.Kai.Editor
{
    public static class WebGlBuild
    {
        [MenuItem("LakeSafe/Build WebGL")]
        public static void Build()
        {
            KaiProjectBootstrap.Generate();
            Directory.CreateDirectory("Builds/WebGL");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { KaiProjectBootstrap.ScenePath },
                locationPathName = "Builds/WebGL",
                target = BuildTarget.WebGL,
                options = BuildOptions.Development
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"WebGL build failed: {report.summary.result}");
        }
    }
}
