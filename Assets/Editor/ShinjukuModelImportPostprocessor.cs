#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Shinjuku.Editor
{
    public class ShinjukuModelImportPostprocessor : AssetPostprocessor
    {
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
    }
}
#endif
