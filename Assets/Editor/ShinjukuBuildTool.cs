// One-click & headless CLI builder for standalone 《咒术回战：新宿决战》 Windows x64 .exe!
#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Shinjuku.Editor
{
    public static class ShinjukuBuildTool
    {
        public static void EnsureTmpEssentials()
        {
            string settingsPath = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
            string pkgPath = Path.GetFullPath("Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage");
            if (!File.Exists(settingsPath) && File.Exists(pkgPath))
            {
                Debug.Log("[ShinjukuBuildTool] Importing TMP Essential Resources from " + pkgPath);
                AssetDatabase.ImportPackage(pkgPath, false);
                AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            }
        }

        private static void EnsureAlwaysIncludedShaders()
        {
            EnsureTmpEssentials();
            string[] required = new[]
            {
                "Standard",
                "Unlit/Color",
                "Unlit/Texture",
                "Legacy Shaders/Particles/Additive",
                "Particles/Additive",
                "Sprites/Default",
                "TextMeshPro/Mobile/Distance Field",
                "TextMeshPro/Distance Field",
                "TextMeshPro/Mobile/Bitmap",
                "TextMeshPro/Bitmap",
                "TextMeshPro/Sprite",
                "WarGod/FireVortex",
                "WarGod/WaterWave",
                "WarGod/SteamDome",
                "WarGod/GpuFlame",
                "WarGod/SlashArc",
                "WarGod/ShockRing",
                "WarGod/NightSky",
                "WarGod/EnemyRune",
                "WarGod/Dissolve",
                "WarGod/UnlimitedVoid",
                "WarGod/BlackHole",
                "WarGod/AnimeToon",
                "WarGod/InstancedUnlit"
            };
            var gfx = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (gfx == null || gfx.Length == 0) return;
            var so = new SerializedObject(gfx[0]);
            var arr = so.FindProperty("m_AlwaysIncludedShaders");
            if (arr == null) return;
            bool changed = false;
            for (int i = 0; i < required.Length; i++)
            {
                Shader sh = Shader.Find(required[i]);
                if (sh == null) continue;
                bool exists = false;
                for (int j = 0; j < arr.arraySize; j++)
                {
                    if (arr.GetArrayElementAtIndex(j).objectReferenceValue == sh) { exists = true; break; }
                }
                if (!exists)
                {
                    int idx = arr.arraySize;
                    arr.InsertArrayElementAtIndex(idx);
                    arr.GetArrayElementAtIndex(idx).objectReferenceValue = sh;
                    changed = true;
                }
            }
            if (changed) { so.ApplyModifiedProperties(); AssetDatabase.SaveAssets(); }
        }

        public static void SetupTmpEssentialsCLI()
        {
            EnsureTmpEssentials();
            EnsureAlwaysIncludedShaders();
            AssetDatabase.SaveAssets();
            Debug.Log("[ShinjukuBuildTool] TMP essentials & shaders verified!");
        }

        [MenuItem("Shinjuku/0. 预烘焙高清贴图与音频优化")]
        public static void OptimizeAssetsMenu()
        {
            ShinjukuModelImportPostprocessor.EnsureAllCharModelsReadable();
            ShinjukuModelImportPostprocessor.EnsureBakedFaceTextures(false);
            ShinjukuModelImportPostprocessor.EnsureAllAudioOptimized();
            Debug.Log("[ShinjukuBuildTool] Assets optimized (baked faces + audio + char FBXs)!");
        }

        [MenuItem("Shinjuku/1. 生成主场景 (ShinjukuMain.unity)")]
        public static void CreateMainScene()
        {
            ShinjukuModelImportPostprocessor.EnsureAllCharModelsReadable();
            ShinjukuModelImportPostprocessor.EnsureBakedFaceTextures(false);
            ShinjukuModelImportPostprocessor.EnsureAllAudioOptimized();
            EnsureAlwaysIncludedShaders();
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            GameObject boot = new GameObject("ShinjukuStandaloneBootstrap");
            var sb = boot.AddComponent<WarGod.Runtime.ShinjukuStandaloneBootstrap>();
#if UNITY_POST_PROCESSING_STACK_V2
            var ppRes = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.PostProcessing.PostProcessResources>(
                "Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset");
            if (ppRes != null)
            {
                sb.postProcessResources = ppRes;
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    var layer = mainCam.gameObject.GetComponent<UnityEngine.Rendering.PostProcessing.PostProcessLayer>();
                    if (layer == null) layer = mainCam.gameObject.AddComponent<UnityEngine.Rendering.PostProcessing.PostProcessLayer>();
                    layer.Init(ppRes);
                    layer.volumeTrigger = mainCam.transform;
                    layer.volumeLayer = ~0;
                    layer.enabled = false;
                }
                Debug.Log("[ShinjukuBuildTool] PostProcessResources bound cleanly!");
            }
#endif
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/ShinjukuMain.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/ShinjukuMain.unity", true) };
            Debug.Log("[ShinjukuBuildTool] ShinjukuMain.unity created!");
        }

        private static string ResolveBuildOutputDir()
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "-buildOutDir" && !string.IsNullOrEmpty(args[i + 1]))
                {
                    return Path.GetFullPath(args[i + 1]);
                }
            }
            string envDir = Environment.GetEnvironmentVariable("SHINJUKU_BUILD_OUT");
            if (!string.IsNullOrEmpty(envDir))
            {
                return Path.GetFullPath(envDir);
            }
            return Path.GetFullPath(Path.Combine(Application.dataPath, "../Builds/Win64"));
        }

        [MenuItem("Shinjuku/2. 一键打包 Windows x64 (.exe)")]
        public static void BuildWindowsCLI()
        {
            CreateMainScene();
            string outDir = ResolveBuildOutputDir();
            Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, "新宿决战.exe");

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/ShinjukuMain.unity" },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log($"[ShinjukuBuildTool] Build finished: {report.summary.result} -> {exePath} ({report.summary.totalSize / (1024 * 1024)} MB)");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
            }
        }
    }
}
#endif
