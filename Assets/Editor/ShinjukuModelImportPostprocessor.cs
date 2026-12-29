#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using WarGod.Runtime;

namespace Shinjuku.Editor
{
    public class ShinjukuModelImportPostprocessor : AssetPostprocessor
    {
        private const string BakedFacesDir = "Assets/Resources/Textures/BakedFaces";

        private void OnPreprocessModel()
        {
            if (string.IsNullOrEmpty(assetPath)) return;
            string norm = assetPath.Replace('\\', '/');
            if (!norm.Contains("Assets/Resources/Models/")) return;

            ModelImporter mi = assetImporter as ModelImporter;
            if (mi == null) return;

            if (norm.Contains("jjk_char_"))
            {
                mi.isReadable = true;
                mi.indexFormat = ModelImporterIndexFormat.Auto;
                mi.meshCompression = ModelImporterMeshCompression.Low;
            }
        }

        private void OnPreprocessTexture()
        {
            if (string.IsNullOrEmpty(assetPath)) return;
            string norm = assetPath.Replace('\\', '/');
            if (!norm.StartsWith(BakedFacesDir + "/", StringComparison.OrdinalIgnoreCase)) return;

            TextureImporter ti = assetImporter as TextureImporter;
            if (ti == null) return;
            ApplyBakedFaceImporterSettings(ti, norm);
        }

        private void OnPreprocessAudio()
        {
            if (string.IsNullOrEmpty(assetPath)) return;
            string norm = assetPath.Replace('\\', '/');
            if (!norm.StartsWith("Assets/Resources/Audio/", StringComparison.OrdinalIgnoreCase)) return;

            AudioImporter ai = assetImporter as AudioImporter;
            if (ai == null) return;
            ApplyOptimizedAudioSettings(ai);
        }

        private static bool ApplyBakedFaceImporterSettings(TextureImporter ti, string normPath)
        {
            TextureWrapMode wantWrap = normPath.EndsWith("marvel_diner_floor.png", StringComparison.OrdinalIgnoreCase)
                ? TextureWrapMode.Repeat
                : TextureWrapMode.Clamp;

            bool dirty = false;
            if (ti.textureType != TextureImporterType.Default) { ti.textureType = TextureImporterType.Default; dirty = true; }
            if (!ti.sRGBTexture) { ti.sRGBTexture = true; dirty = true; }
            if (ti.alphaSource != TextureImporterAlphaSource.None) { ti.alphaSource = TextureImporterAlphaSource.None; dirty = true; }
            if (!ti.mipmapEnabled) { ti.mipmapEnabled = true; dirty = true; }
            if (ti.anisoLevel != 4) { ti.anisoLevel = 4; dirty = true; }
            if (ti.filterMode != FilterMode.Bilinear) { ti.filterMode = FilterMode.Bilinear; dirty = true; }
            if (ti.wrapMode != wantWrap) { ti.wrapMode = wantWrap; dirty = true; }
            if (ti.isReadable) { ti.isReadable = false; dirty = true; }
            if (ti.textureCompression != TextureImporterCompression.CompressedHQ) { ti.textureCompression = TextureImporterCompression.CompressedHQ; dirty = true; }
            if (ti.maxTextureSize < 1024) { ti.maxTextureSize = 1024; dirty = true; }
            return dirty;
        }

        private static bool ApplyOptimizedAudioSettings(AudioImporter ai)
        {
            bool dirty = false;
            if (!ai.loadInBackground) { ai.loadInBackground = true; dirty = true; }
            if (ai.ambisonic) { ai.ambisonic = false; dirty = true; }

            AudioImporterSampleSettings s = ai.defaultSampleSettings;
            bool sampleDirty = false;
            if (s.loadType != AudioClipLoadType.CompressedInMemory) { s.loadType = AudioClipLoadType.CompressedInMemory; sampleDirty = true; }
            if (s.compressionFormat != AudioCompressionFormat.Vorbis) { s.compressionFormat = AudioCompressionFormat.Vorbis; sampleDirty = true; }
            if (Mathf.Abs(s.quality - 0.72f) > 0.02f) { s.quality = 0.72f; sampleDirty = true; }
            if (!s.preloadAudioData) { s.preloadAudioData = true; sampleDirty = true; }
            if (sampleDirty)
            {
                ai.defaultSampleSettings = s;
                dirty = true;
            }
            return dirty;
        }

        public static void EnsureAllCharModelsReadable()
        {
            string[] guids = AssetDatabase.FindAssets("jjk_char_ t:Model", new[] { "Assets/Resources/Models" });
            int updated = 0;
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                ModelImporter mi = AssetImporter.GetAtPath(path) as ModelImporter;
                if (mi == null) continue;
                if (!mi.isReadable || mi.meshCompression != ModelImporterMeshCompression.Low)
                {
                    mi.isReadable = true;
                    mi.indexFormat = ModelImporterIndexFormat.Auto;
                    mi.meshCompression = ModelImporterMeshCompression.Low;
                    mi.SaveAndReimport();
                    updated++;
                }
            }
            if (updated > 0)
                Debug.Log("[ShinjukuModelImport] Enabled Read/Write & Low compression on " + updated + " character FBXs.");
        }

        public static void EnsureBakedFaceTextures(bool forceRebuild = false)
        {
            Directory.CreateDirectory(BakedFacesDir);
            var specs = new Tuple<string, Func<Texture2D>>[]
            {
                Tuple.Create("sukuna", (Func<Texture2D>)ShinjukuFaceTextures.Sukuna),
                Tuple.Create("gojo", (Func<Texture2D>)ShinjukuFaceTextures.Gojo),
                Tuple.Create("yujo", (Func<Texture2D>)ShinjukuFaceTextures.Yujo),
                Tuple.Create("kashimo", (Func<Texture2D>)ShinjukuFaceTextures.Kashimo),
                Tuple.Create("yuji", (Func<Texture2D>)ShinjukuFaceTextures.Yuji),
                Tuple.Create("higuruma", (Func<Texture2D>)ShinjukuFaceTextures.Higuruma),
                Tuple.Create("yuta", (Func<Texture2D>)ShinjukuFaceTextures.Yuta),
                Tuple.Create("maki", (Func<Texture2D>)ShinjukuFaceTextures.Maki),
                Tuple.Create("kusakabe", (Func<Texture2D>)ShinjukuFaceTextures.Kusakabe),
                Tuple.Create("choso", (Func<Texture2D>)ShinjukuFaceTextures.Choso),
                Tuple.Create("todo", (Func<Texture2D>)ShinjukuFaceTextures.Todo),
                Tuple.Create("miguel", (Func<Texture2D>)ShinjukuFaceTextures.Miguel),
                Tuple.Create("larue", (Func<Texture2D>)ShinjukuFaceTextures.Larue),
                Tuple.Create("angel", (Func<Texture2D>)ShinjukuFaceTextures.Angel),
                Tuple.Create("nobara", (Func<Texture2D>)ShinjukuFaceTextures.Nobara),
                Tuple.Create("marvel_spidey_mask", (Func<Texture2D>)MarvelTextures.FatSpideyMask),
                Tuple.Create("marvel_clown_face", (Func<Texture2D>)MarvelTextures.ClownFace),
                Tuple.Create("marvel_dog_face", (Func<Texture2D>)MarvelTextures.DogGuardFace),
                Tuple.Create("marvel_narrator_face", (Func<Texture2D>)MarvelTextures.NarratorFace),
                Tuple.Create("marvel_raccoon_face", (Func<Texture2D>)MarvelTextures.RaccoonFace),
                Tuple.Create("marvel_diner_floor", (Func<Texture2D>)MarvelTextures.CheckeredDinerFloor),
            };

            bool anyMissing = forceRebuild;
            if (!anyMissing)
            {
                for (int i = 0; i < specs.Length; i++)
                {
                    if (!File.Exists(BakedFacesDir + "/" + specs[i].Item1 + ".png"))
                    {
                        anyMissing = true;
                        break;
                    }
                }
            }

            int written = 0;
            if (anyMissing)
            {
                ShinjukuFaceTextures.AllowPrebakedLoad = false;
                MarvelTextures.AllowPrebakedLoad = false;
                ShinjukuFaceTextures.ClearCache();
                MarvelTextures.ClearCache();
                try
                {
                    for (int i = 0; i < specs.Length; i++)
                    {
                        string assetPath = BakedFacesDir + "/" + specs[i].Item1 + ".png";
                        if (!forceRebuild && File.Exists(assetPath)) continue;
                        Texture2D tex = specs[i].Item2();
                        if (tex != null)
                        {
                            byte[] png = tex.EncodeToPNG();
                            if (png != null && png.Length > 0)
                            {
                                File.WriteAllBytes(assetPath, png);
                                written++;
                            }
                            UnityEngine.Object.DestroyImmediate(tex);
                        }
                    }
                }
                finally
                {
                    ShinjukuFaceTextures.ClearCache();
                    MarvelTextures.ClearCache();
                    ShinjukuFaceTextures.AllowPrebakedLoad = true;
                    MarvelTextures.AllowPrebakedLoad = true;
                }

                if (written > 0)
                {
                    AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                    Debug.Log("[ShinjukuModelImport] Pre-baked " + written + " HD face/Marvel PNG textures to " + BakedFacesDir);
                }
            }

            int reimported = 0;
            for (int i = 0; i < specs.Length; i++)
            {
                string path = BakedFacesDir + "/" + specs[i].Item1 + ".png";
                TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
                if (ti == null) continue;
                if (ApplyBakedFaceImporterSettings(ti, path))
                {
                    ti.SaveAndReimport();
                    reimported++;
                }
            }
            if (reimported > 0)
                Debug.Log("[ShinjukuModelImport] Verified CompressedHQ & non-readable settings on " + reimported + " baked face textures.");
        }

        public static void EnsureAllAudioOptimized()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources/Audio")) return;
            string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Resources/Audio" });
            int updated = 0;
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                AudioImporter ai = AssetImporter.GetAtPath(path) as AudioImporter;
                if (ai == null) continue;
                if (ApplyOptimizedAudioSettings(ai))
                {
                    ai.SaveAndReimport();
                    updated++;
                }
            }
            if (updated > 0)
                Debug.Log("[ShinjukuModelImport] Optimized AudioImporter (CompressedInMemory + Vorbis + LoadInBackground) on " + updated + " audio clips.");
        }
    }
}
#endif
