using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    public static class SubmarineTrainingBuild
    {
        private const string ScenePath = "Assets/Scenes/SubmarineTraining.unity";
        private const string ExecutableName = "BlueTheaterSubmarineTraining.exe";

        [MenuItem("Blue Theater/Build Submarine Training for Windows")]
        public static void BuildWindows()
        {
            Build("Builds/SubmarineTraining", Array.Empty<string>());
        }

        public static void BuildVerification()
        {
            Build("Builds/SubmarineTrainingVerification/Player", new[] { "SUBMARINE_TRAINING_VERIFICATION" });
        }

        private static void Build(string outputFolder, string[] scriptingDefines)
        {
            string projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string directory = Path.Combine(projectPath, outputFolder);
            Directory.CreateDirectory(directory);

            BuildSummary summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                target = BuildTarget.StandaloneWindows64,
                locationPathName = Path.Combine(directory, ExecutableName),
                options = BuildOptions.None,
                extraScriptingDefines = scriptingDefines
            }).summary;

            Debug.Log($"[Submarine training build] {summary.result}; errors: {summary.totalErrors}; warnings: {summary.totalWarnings}; {summary.outputPath}");
            if (summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Could not build the submarine training scene.");
        }
    }
}
