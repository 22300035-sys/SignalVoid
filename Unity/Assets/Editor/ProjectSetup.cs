using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SignalVoid.Editor
{
    public sealed class OriginalArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/Resources/Characters/",StringComparison.Ordinal)) return;
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.Default;
            importer.filterMode=FilterMode.Point;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.maxTextureSize=512; importer.mipmapEnabled=false;
            importer.alphaIsTransparency=true;
        }
    }
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        static ProjectSetup() { EditorApplication.delayCall+=EnsureScene; }
        [MenuItem("Signal Void/Prepare project")]
        public static void EnsureScene()
        {
            const string path="Assets/Scenes/SignalVoid.unity";
            if(!File.Exists(path))
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode) return;
                var current=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                bool untitled=string.IsNullOrEmpty(current.path);
                if(untitled && current.isDirty)
                {
                    Debug.LogWarning("Guarda tu escena actual antes de usar Signal Void > Prepare project.");
                    return;
                }
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,untitled?NewSceneMode.Single:NewSceneMode.Additive);
                EditorSceneManager.SaveScene(scene,path);
                if(!untitled) EditorSceneManager.CloseScene(scene,true);
                AssetDatabase.Refresh();
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
            PlayerSettings.companyName="Signal Void"; PlayerSettings.productName="Signal Void";
            PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.runInBackground=true;
            var active=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(!EditorApplication.isPlayingOrWillChangePlaymode && string.IsNullOrEmpty(active.path) && !active.isDirty)
                EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        }
        [MenuItem("Signal Void/Build Windows x64")]
        public static void BuildWindows()
        {
            EnsureScene();
            if(!File.Exists("Assets/Scenes/SignalVoid.unity")) throw new Exception("Guarda tu escena y ejecuta Prepare project antes de compilar.");
            Directory.CreateDirectory("Builds/Windows");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{"Assets/Scenes/SignalVoid.unity"},locationPathName="Builds/Windows/SignalVoid.exe",
                target=BuildTarget.StandaloneWindows64,options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Windows build failed: "+report.summary.result);
            Debug.Log("SIGNAL_VOID_BUILD_OK");
        }
    }
}

