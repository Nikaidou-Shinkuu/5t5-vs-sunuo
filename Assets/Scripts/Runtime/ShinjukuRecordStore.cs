// Local JSON persistence wrapper for ShinjukuRecordData (clear records, shortest clear times & dual-ending badges).
using System;
using System.IO;
using System.Text;
using UnityEngine;
using WarGod.Core;

namespace WarGod.Runtime
{
    public class ShinjukuRecordStore
    {
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        public ShinjukuRecordData Data { get; private set; }
        public string FilePath { get; private set; }
        public bool MemoryOnly { get; private set; }

        public ShinjukuRecordStore(bool memoryOnlyMode = false, string customPath = null)
        {
            MemoryOnly = memoryOnlyMode;
            FilePath = string.IsNullOrEmpty(customPath)
                ? Path.Combine(Application.persistentDataPath, "shinjuku_records.json")
                : customPath;
            Data = new ShinjukuRecordData();
            Load();
        }

        public void Load()
        {
            if (MemoryOnly || string.IsNullOrEmpty(FilePath))
            {
                Data = new ShinjukuRecordData();
                return;
            }
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath, Utf8NoBom);
                    Data = ShinjukuRecordData.FromJson(json);
                    return;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[ShinjukuRecordStore] Failed to load records from " + FilePath + ": " + ex.Message);
            }
            Data = new ShinjukuRecordData();
        }

        public void Save()
        {
            if (MemoryOnly || Data == null || string.IsNullOrEmpty(FilePath)) return;
            try
            {
                string dir = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, Data.ToJson(), Utf8NoBom);
                if (File.Exists(FilePath)) File.Delete(FilePath);
                File.Move(tmp, FilePath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[ShinjukuRecordStore] Failed to save records to " + FilePath + ": " + ex.Message);
            }
        }
    }
}
