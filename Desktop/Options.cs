using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using WarGod.Core;

namespace Night
{
    enum Key
    {
        Front, Back, Left, Right, Dodge, Shoot, Strike, Fire, Field, Summon, Recover, Slash, Shield, Lock, Camera, Finish
    }

    // One small versioned text file, replaced only after a complete write.
    sealed class Options
    {
        public static readonly int[] Defaults = { 'W', 'S', 'A', 'D', 340, 'J', 'K', 'E', 'Q', 'C', 'F', 'Z', 'X', 258, 'V', 'R' };
        public static readonly string[] Actions = { "前进", "后退", "向左", "向右", "闪避", "远程斩击", "近身重击", "火矢", "展开领域", "召唤", "治疗", "蓄力斩", "结印", "锁定目标", "切换视角", "终结技" };
        public int[] Keys = (int[])Defaults.Clone();
        public int Master = 80, Bgm = 70, Sfx = 80, Sensitivity = 100, Quality = 1;
        public bool InvertY, Full, Quiet, Assist, ShowFps;
        public readonly string FileName;
        public ShinjukuProgress Progress;
        public bool SaveError;
        public Options(string dir)
        {
            FileName = Path.Combine(dir, "settings.ini");
            Progress = new ShinjukuProgress(0, 0);
            if (!Read(FileName))
                Read(FileName + ".bak");
        }
        static int Get(Dictionary<string, int> fields, string key, int otherwise, int min, int max)
        {
            int v;
            return fields.TryGetValue(key, out v) && v >= min && v <= max ? v : otherwise;
        }
        bool Read(string file)
        {
            try
            {
                if (!File.Exists(file) || new FileInfo(file).Length > 32768)
                    return false;
                var pairs = new Dictionary<string, int>();
                foreach (string line in File.ReadAllLines(file))
                {
                    var values = line.Split('=');
                    int n;
                    if (values.Length == 2 && int.TryParse(values[1], out n))
                        pairs[values[0]] = n;
                }
                if (Get(pairs, "schema", 0, 1, 1) != 1 || Get(pairs, "complete", 0, 1, 1) != 1 ||
                    !pairs.ContainsKey("round") || !pairs.ContainsKey("endings"))
                    return false;
                Master = Get(pairs, "master", 80, 0, 100);
                Bgm = Get(pairs, "music", 70, 0, 100);
                Sfx = Get(pairs, "sfx", 80, 0, 100);
                Sensitivity = Get(pairs, "sensitivity", 100, 25, 250);
                Quality = Get(pairs, "quality", 1, 0, 2);
                InvertY = Get(pairs, "invert", 0, 0, 1) == 1;
                Full = Get(pairs, "fullscreen", 0, 0, 1) == 1;
                Quiet = Get(pairs, "calm", 0, 0, 1) == 1;
                Assist = Get(pairs, "assist", 0, 0, 1) == 1;
                ShowFps = Get(pairs, "fps", 0, 0, 1) == 1;
                Progress = new ShinjukuProgress(pairs["round"], pairs["endings"]);
                var seen = new HashSet<int>();
                var keys = (int[])Defaults.Clone();
                for (int i = 0; i < Keys.Length; i++)
                {
                    int k = Get(pairs, "key" + i, Defaults[i], 0, 348);
                    if (!Allowed(k) || !seen.Add(k))
                        return true;
                    keys[i] = k;
                }
                Keys = keys;
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
        public bool Save()
        {
            try
            {
                var b = new StringBuilder();
                b.AppendLine("schema=1");
                b.AppendLine("round=" + Progress.SavedRound);
                b.AppendLine("endings=" + Progress.Endings);
                b.AppendLine("master=" + Master);
                b.AppendLine("music=" + Bgm);
                b.AppendLine("sfx=" + Sfx);
                b.AppendLine("sensitivity=" + Sensitivity);
                b.AppendLine("quality=" + Quality);
                b.AppendLine("invert=" + (InvertY ? 1 : 0));
                b.AppendLine("fullscreen=" + (Full ? 1 : 0));
                b.AppendLine("calm=" + (Quiet ? 1 : 0));
                b.AppendLine("assist=" + (Assist ? 1 : 0));
                b.AppendLine("fps=" + (ShowFps ? 1 : 0));
                for (int i = 0; i < Keys.Length; i++)
                    b.AppendLine("key" + i + "=" + Keys[i]);
                b.AppendLine("complete=1");
                string tmp = FileName + ".tmp";
                File.WriteAllText(tmp, b.ToString(), Encoding.UTF8);
                if (File.Exists(FileName))
                    File.Replace(tmp, FileName, FileName + ".bak");
                else
                    File.Move(tmp, FileName);
                SaveError = false;
                return true;
            }
            catch (Exception ex)
            {
                if (!(ex is IOException || ex is UnauthorizedAccessException))
                    throw;
                Entry.Log("Save failed " + ex.Message);
                SaveError = true;
                return false;
            }
        }
        public static bool Allowed(int k)
        {
            return (k >= 'A' && k <= 'Z' && k != 'P') || (k >= '4' && k <= '9') || k == '0' || k == 258 || k == 340 || k == 341 || k == 342;
        }
        public bool Assign(int id, int key)
        {
            if (!Allowed(key) || id < 0 || id >= Keys.Length)
                return false;
            int old = Array.IndexOf(Keys, key);
            if (old >= 0)
                Keys[old] = Keys[id];
            Keys[id] = key;
            return true;
        }
        public string Name(Key key)
        {
            int code = Keys[(int)key];
            switch (code)
            {
                case 258:
                    return "Tab";
                case 340:
                    return "Shift";
                case 341:
                    return "Ctrl";
                case 342:
                    return "Alt";
                default:
                    return ((char)code).ToString();
            }
        }
        public bool Down(Key key)
        {
            int k = Keys[(int)key];
            return Controls.Down(k) || (k >= 340 && k <= 342 && Controls.Down(k + 4));
        }
        public bool Press(Key key)
        {
            int k = Keys[(int)key];
            return Controls.Press(k) || (k >= 340 && k <= 342 && Controls.Press(k + 4));
        }
    }
}
