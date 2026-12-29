// Runtime dynamic CJK & symbol TextMeshPro SDF font helper with cached shared outline materials.
// Follows TMP CJK best practices: samplingPointSize=40, atlasPadding=4 (10% ratio), Scale=1, multi-atlas Dynamic.
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace WarGod.Runtime
{
    public static class TmpFontHelper
    {
        private static TMP_FontAsset _mainFont;
        private static TMP_FontAsset _symbolFont;
        private static readonly Dictionary<int, Material> _outlineMatCache = new Dictionary<int, Material>();

        public static TMP_FontAsset GetMainFont(Font legacyFallback = null)
        {
            if (_mainFont != null) return _mainFont;

            string[] cjkCandidates = new[]
            {
                "msyh.ttc", "msyh.ttf", "msyhbd.ttc",
                "deng.ttf", "dengb.ttf",
                "simhei.ttf", "simsun.ttc", "arialuni.ttf"
            };
            string[] symCandidates = new[]
            {
                "seguisym.ttf", "seguiemj.ttf", "segoeui.ttf", "arial.ttf"
            };

            string[] osPaths = GetAllOsFontPaths();
            string cjkPath = FindMatchingFontPath(osPaths, cjkCandidates);
            if (!string.IsNullOrEmpty(cjkPath))
                _mainFont = TryCreateDynamicFontFromPath(cjkPath, "ShinjukuCJK_SDF", 40, 4, 2048, 2048);

            if (_mainFont == null && legacyFallback != null)
            {
                try
                {
                    _mainFont = TMP_FontAsset.CreateFontAsset(
                        legacyFallback, 40, 4, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
                    if (_mainFont != null) _mainFont.name = "ShinjukuLegacy_SDF";
                }
                catch { _mainFont = null; }
            }

            if (_mainFont == null)
                _mainFont = TMP_Settings.defaultFontAsset;

            if (_mainFont != null)
            {
                string symPath = FindMatchingFontPath(osPaths, symCandidates);
                if (!string.IsNullOrEmpty(symPath))
                    _symbolFont = TryCreateDynamicFontFromPath(symPath, "ShinjukuSymbol_SDF", 40, 4, 1024, 1024);

                if (_mainFont.fallbackFontAssetTable == null)
                    _mainFont.fallbackFontAssetTable = new List<TMP_FontAsset>();

                if (_symbolFont != null && !_mainFont.fallbackFontAssetTable.Contains(_symbolFont))
                    _mainFont.fallbackFontAssetTable.Add(_symbolFont);

                if (TMP_Settings.defaultFontAsset != null && TMP_Settings.defaultFontAsset != _mainFont
                    && !_mainFont.fallbackFontAssetTable.Contains(TMP_Settings.defaultFontAsset))
                {
                    _mainFont.fallbackFontAssetTable.Add(TMP_Settings.defaultFontAsset);
                }

                try
                {
                    List<TMP_FontAsset> globalFb = TMP_Settings.fallbackFontAssets;
                    if (globalFb != null && !globalFb.Contains(_mainFont))
                        globalFb.Add(_mainFont);
                }
                catch { }
            }

            return _mainFont;
        }

        private static string[] GetAllOsFontPaths()
        {
            List<string> all = new List<string>();
            try
            {
                string[] unityPaths = Font.GetPathsToOSFonts();
                if (unityPaths != null) all.AddRange(unityPaths);
            }
            catch { }

            try
            {
                string winFonts = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
                if (!string.IsNullOrEmpty(winFonts) && Directory.Exists(winFonts))
                {
                    string[] extra = new[] { "msyh.ttc", "msyhbd.ttc", "Deng.ttf", "simhei.ttf", "simsun.ttc", "seguisym.ttf", "seguiemj.ttf", "arial.ttf" };
                    for (int i = 0; i < extra.Length; i++)
                    {
                        string p = Path.Combine(winFonts, extra[i]);
                        if (File.Exists(p)) all.Add(p);
                    }
                }
            }
            catch { }

            return all.ToArray();
        }

        private static string FindMatchingFontPath(string[] osPaths, string[] preferredNames)
        {
            if (osPaths == null || osPaths.Length == 0) return null;
            for (int p = 0; p < preferredNames.Length; p++)
            {
                string want = preferredNames[p].ToLowerInvariant();
                for (int i = 0; i < osPaths.Length; i++)
                {
                    string full = osPaths[i];
                    if (string.IsNullOrEmpty(full)) continue;
                    string fn = Path.GetFileName(full).ToLowerInvariant();
                    if (fn == want && File.Exists(full)) return full;
                }
            }
            return null;
        }

        private static TMP_FontAsset TryCreateDynamicFontFromPath(string path, string assetName, int ptSize, int padding, int w, int h)
        {
            try
            {
                Font f = new Font(path);
                TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(
                    f, ptSize, padding, GlyphRenderMode.SDFAA, w, h, AtlasPopulationMode.Dynamic, true);
                if (fa != null)
                {
                    fa.name = assetName;
                    var fi = fa.faceInfo;
                    fi.scale = 1f;
                    fa.faceInfo = fi;
                }
                return fa;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[TmpFontHelper] Failed creating dynamic TMP font from " + path + ": " + ex.Message);
                return null;
            }
        }

        public static TextAlignmentOptions ToTmpAlign(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.UpperLeft: return TextAlignmentOptions.TopLeft;
                case TextAnchor.UpperCenter: return TextAlignmentOptions.Top;
                case TextAnchor.UpperRight: return TextAlignmentOptions.TopRight;
                case TextAnchor.MiddleLeft: return TextAlignmentOptions.MidlineLeft;
                case TextAnchor.MiddleCenter: return TextAlignmentOptions.Center;
                case TextAnchor.MiddleRight: return TextAlignmentOptions.MidlineRight;
                case TextAnchor.LowerLeft: return TextAlignmentOptions.BottomLeft;
                case TextAnchor.LowerCenter: return TextAlignmentOptions.Bottom;
                case TextAnchor.LowerRight: return TextAlignmentOptions.BottomRight;
                default: return TextAlignmentOptions.Center;
            }
        }

        public static void ConfigureOutline(TextMeshProUGUI lbl, Color outlineColor, float width = 0.20f)
        {
            if (lbl == null || lbl.font == null || lbl.font.material == null) return;
            Color32 c32 = outlineColor;
            int key = lbl.font.GetInstanceID() ^ (c32.r << 24) ^ (c32.g << 16) ^ (c32.b << 8) ^ c32.a ^ Mathf.RoundToInt(width * 1000f);
            Material mat;
            if (!_outlineMatCache.TryGetValue(key, out mat) || mat == null)
            {
                mat = new Material(lbl.font.material);
                mat.name = lbl.font.name + "_OutlinePreset";
                Shader sdfFull = ProceduralMaterials.GetShader("TextMeshPro/Distance Field");
                if (sdfFull != null) mat.shader = sdfFull;
                mat.EnableKeyword("OUTLINE_ON");
                if (mat.HasProperty(ShaderUtilities.ID_OutlineWidth))
                    mat.SetFloat(ShaderUtilities.ID_OutlineWidth, Mathf.Clamp(width, 0f, 0.5f));
                if (mat.HasProperty(ShaderUtilities.ID_OutlineColor))
                    mat.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
                _outlineMatCache[key] = mat;
            }
            lbl.fontSharedMaterial = mat;
        }
    }
}
