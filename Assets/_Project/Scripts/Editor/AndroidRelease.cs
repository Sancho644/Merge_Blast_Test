using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MergeBlast.Editor
{
    public static class AndroidRelease
    {
        private const string Main = "Assets/_Project/Scenes/Main.unity";
        private const string Track = "neon_sign_circuit_bpm145.ogg";
        private const string LocalMusic = "Assets/ThirdParty/LocalAudio/Resources/MergeBlast/Audio/" + Track;
        private const string Apk = "Builds/Android/MergeBlastOverload.apk";

        [MenuItem("Tools/Merge Blast/Import Local Battle Music")]
        public static void ImportBattleMusic()
        {
            string source = "_SourceAssets/Audio/" + Track;
            if (!File.Exists(source))
                throw new BuildFailedException("Local battle track is missing: " + source);
            Directory.CreateDirectory(Path.GetDirectoryName(LocalMusic));
            File.Copy(source, LocalMusic, true);
            AssetDatabase.ImportAsset(LocalMusic, ImportAssetOptions.ForceSynchronousImport);
            var importer = (AudioImporter)AssetImporter.GetAtPath(LocalMusic);
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = .7f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        [MenuItem("Tools/Merge Blast/Build Android Release")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new BuildFailedException("Build from Edit Mode.");
            if (!AssetDatabase.LoadAssetAtPath<AudioClip>(LocalMusic))
                ImportBattleMusic();
            var idle = AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/ThirdParty/CraftPix/Resources" });
            if (idle.Length < 168)
                LocalCraftPixImport.Run();

            Directory.CreateDirectory(Path.GetDirectoryName(Apk));
            Directory.CreateDirectory("Logs");
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Main },
                locationPathName = Apk,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });
            File.WriteAllText("Logs/AndroidRelease-result.txt",
                $"{report.summary.result}; bytes={report.summary.totalSize}; errors={report.summary.totalErrors}; warnings={report.summary.totalWarnings}; options={report.summary.options}");
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"Android build {report.summary.result}. See Editor log.");
        }
    }
}
