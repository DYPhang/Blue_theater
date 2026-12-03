using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace BlueTheater.SubmarineTraining
{
    public static class SubmarineTrainingBuild
    {
        private const string TrainingScene = "Assets/Scenes/SubmarineTraining.unity";
        private const string EvacuationScene = "Assets/Scenes/SubmarineEvacuation.unity";
        private const string TrainingExecutable = "BlueTheaterSubmarineTraining.exe";
        private const string EvacuationExecutable = "BlueTheaterEvacuation.exe";

        [MenuItem("Blue Theater/Build Submarine Training for Windows")]
        public static void BuildWindows()
        {
            Build("Builds/SubmarineTraining", TrainingExecutable, new[] { TrainingScene }, Array.Empty<string>());
        }

        [MenuItem("Blue Theater/Build Submarine Evacuation for Windows")]
        public static void BuildEvacuationWindows()
        {
            Build("Builds/SubmarineEvacuation", EvacuationExecutable, new[] { EvacuationScene }, Array.Empty<string>());
        }

        public static void BuildVerification()
        {
            Build("Builds/SubmarineTrainingVerification/Player", TrainingExecutable, new[] { TrainingScene, EvacuationScene },
                new[] { "SUBMARINE_TRAINING_VERIFICATION" });
        }

        private static void Build(string outputFolder, string executable, string[] scenes, string[] scriptingDefines)
        {
            string projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string directory = Path.Combine(projectPath, outputFolder);
            Directory.CreateDirectory(directory);

            BuildSummary summary = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                target = BuildTarget.StandaloneWindows64,
                locationPathName = Path.Combine(directory, executable),
                options = BuildOptions.None,
                extraScriptingDefines = scriptingDefines
            }).summary;

            Debug.Log($"[Submarine training build] {summary.result}; errors: {summary.totalErrors}; warnings: {summary.totalWarnings}; {summary.outputPath}");
            if (summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Could not build {executable}.");
        }
    }
}
