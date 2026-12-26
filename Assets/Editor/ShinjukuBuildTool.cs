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
        private static void EnsureAlwaysIncludedShaders()
        {
            string[] required = new[]
            {
                "Standard",
                "Unlit/Color",
                "Unlit/Texture",
                "Legacy Shaders/Particles/Additive",
                "Particles/Additive",
                "Sprites/Default",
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
                "WarGod/BlackHole"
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

        [MenuItem("Shinjuku/1. 生成主场景 (ShinjukuMain.unity)")]
        public static void CreateMainScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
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

        [MenuItem("Shinjuku/2. 一键打包 Windows x64 (.exe)")]
        public static void BuildWindowsCLI()
        {
            // Build the checked-in scene as-is. Regeneration is a separate, explicit action.
            const string scene = "Assets/Scenes/ShinjukuMain.unity";
            if (!File.Exists(scene)) throw new FileNotFoundException("Missing main scene", scene);
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EnsureAlwaysIncludedShaders();
            string root = Directory.GetParent(Application.dataPath).FullName;
            string target = Path.Combine("Builds", "Windows");
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (!string.Equals(args[i], "-shinjukuOutput", StringComparison.OrdinalIgnoreCase)) continue;
                if (++i >= args.Length || string.IsNullOrWhiteSpace(args[i]) || args[i].StartsWith("-"))
                    throw new ArgumentException("-shinjukuOutput requires a directory.");
                target = args[i];
            }
            string outDir = Path.GetFullPath(Path.Combine(root, target));
            string normalized = outDir.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            foreach (string reserved in new[] { "Assets", "Packages", "ProjectSettings", "Library" })
            {
                if (normalized.StartsWith(Path.Combine(root, reserved) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Choose a build folder outside " + reserved);
            }
            if (string.Equals(normalized, root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Use a dedicated build folder, not the project root.");
            Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, "新宿决战.exe");

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { scene },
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
