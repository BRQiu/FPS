using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SixTargets.Editor
{
    public static class BuildGame
    {
        [MenuItem("Six Targets/Build Windows x64")]
        public static void BuildWindows()
        {
            ProjectSetup.Apply();

            Directory.CreateDirectory("Builds");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SampleScene.unity" },
                locationPathName = "Builds/SixTargets.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception("Build failed: " + report.summary.result);
            }

            Debug.Log("Build succeeded: " + Path.GetFullPath(options.locationPathName));
        }
    }
}
