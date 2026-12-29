// Strict C# 5.0 pure-logic records, shortest clear times & dual-ending badge JSON model.
// Zero UnityEngine dependencies; compiles cleanly with .NET Framework 4.0 csc.exe.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace WarGod.Core
{
    public class ShinjukuRecordData
    {
        public const int ROUND_COUNT = 13;

        public int version;
        public int[] roundClears;
        public float[] roundBestSec;
        public int fullGauntletClears;
        public float bestFullGauntletSec;
        public bool endingCanonUnlocked;
        public int endingCanonCount;
        public bool endingIfUnlocked;
        public int endingIfCount;
        public bool endingMarvelUnlocked;
        public int endingMarvelCount;
        public int totalVictories;
        public int totalDefeats;
        public string lastUpdatedUtc;

        public ShinjukuRecordData()
        {
            version = 1;
            roundClears = new int[ROUND_COUNT];
            roundBestSec = new float[ROUND_COUNT];
            lastUpdatedUtc = "";
        }

        public void EnsureArrays()
        {
            if (version <= 0) version = 1;
            if (roundClears == null || roundClears.Length != ROUND_COUNT)
            {
                int[] next = new int[ROUND_COUNT];
                if (roundClears != null)
                {
                    int n = Math.Min(roundClears.Length, ROUND_COUNT);
                    for (int i = 0; i < n; i++) next[i] = Math.Max(0, roundClears[i]);
                }
                roundClears = next;
            }
            if (roundBestSec == null || roundBestSec.Length != ROUND_COUNT)
            {
                float[] next = new float[ROUND_COUNT];
                if (roundBestSec != null)
                {
                    int n = Math.Min(roundBestSec.Length, ROUND_COUNT);
                    for (int i = 0; i < n; i++) next[i] = roundBestSec[i] > 0f ? roundBestSec[i] : 0f;
                }
                roundBestSec = next;
            }
            if (lastUpdatedUtc == null) lastUpdatedUtc = "";
        }

        private void StampNow()
        {
            lastUpdatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        public bool RecordRoundClear(int round1Based, float elapsedSec)
        {
            EnsureArrays();
            int idx = round1Based - 1;
            if (idx < 0 || idx >= ROUND_COUNT) return false;
            roundClears[idx] = roundClears[idx] + 1;
            bool isNewBest = false;
            if (elapsedSec > 0.05f && (roundBestSec[idx] <= 0f || elapsedSec < roundBestSec[idx]))
            {
                roundBestSec[idx] = elapsedSec;
                isNewBest = true;
            }
            StampNow();
            return isNewBest;
        }

        public bool RecordFullGauntletClear(float totalElapsedSec)
        {
            EnsureArrays();
            fullGauntletClears++;
            bool isNewBest = false;
            if (totalElapsedSec > 0.05f && (bestFullGauntletSec <= 0f || totalElapsedSec < bestFullGauntletSec))
            {
                bestFullGauntletSec = totalElapsedSec;
                isNewBest = true;
            }
            StampNow();
            return isNewBest;
        }

        // endingKind: 1=Canon (Blobkuna), 2=IF (Sukuna Reigns), 3=Marvel Crossover
        public bool RecordEnding(int endingKind)
        {
            EnsureArrays();
            totalVictories++;
            bool newlyUnlocked = false;
            if (endingKind == 1)
            {
                if (!endingCanonUnlocked) newlyUnlocked = true;
                endingCanonUnlocked = true;
                endingCanonCount++;
            }
            else if (endingKind == 2)
            {
                if (!endingIfUnlocked) newlyUnlocked = true;
                endingIfUnlocked = true;
                endingIfCount++;
            }
            else if (endingKind == 3)
            {
                if (!endingMarvelUnlocked) newlyUnlocked = true;
                endingMarvelUnlocked = true;
                endingMarvelCount++;
            }
            StampNow();
            return newlyUnlocked;
        }

        public void RecordDefeat()
        {
            EnsureArrays();
            totalDefeats++;
            StampNow();
        }

        public int ClearedRoundCount()
        {
            EnsureArrays();
            int c = 0;
            for (int i = 0; i < ROUND_COUNT; i++)
                if (roundClears[i] > 0) c++;
            return c;
        }

        public int DualEndingBadgeCount()
        {
            return (endingCanonUnlocked ? 1 : 0) + (endingIfUnlocked ? 1 : 0);
        }

        public int TotalBadgeCount()
        {
            return DualEndingBadgeCount() + (endingMarvelUnlocked ? 1 : 0);
        }

        public static string GetRoundTitle(int round1Based)
        {
            switch (round1Based)
            {
                case 1: return "第 1 战 · 五条悟";
                case 2: return "第 2 战 · 鹿紫云一";
                case 3: return "第 3 战 · 虎杖 & 日车";
                case 4: return "第 4 战 · 虎杖 & 乙骨";
                case 5: return "第 5 战 · 禅院真希";
                case 6: return "第 6 战 · 日下部笃也";
                case 7: return "第 7 战 · 米格尔 & 拉鲁";
                case 8: return "第 8 战 · 觉醒虎杖 & 胀相";
                case 9: return "第 9 战 · 东堂葵 & 虎杖";
                case 10: return "第 10 战 · 骨条悟";
                case 11: return "第 11 战 · 来栖华（天使）";
                case 12: return "第 12 战 · 神秘农家乐";
                case 13: return "隐藏彩蛋 · 漫威联动";
                default: return "未知关卡";
            }
        }

        public static string FormatTime(float sec)
        {
            if (sec <= 0f || float.IsNaN(sec) || float.IsInfinity(sec)) return "--:--";
            int totalCs = (int)Math.Round(sec * 100.0);
            int cs = totalCs % 100;
            int totalSec = totalCs / 100;
            int mins = totalSec / 60;
            int remSec = totalSec % 60;
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}.{2:00}", mins, remSec, cs);
        }

        private static string EscapeJsonString(string s)
        {
            if (s == null) return "";
            StringBuilder sb = new StringBuilder(s.Length + 8);
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (ch == '\\') sb.Append("\\\\");
                else if (ch == '"') sb.Append("\\\"");
                else if (ch == '\n') sb.Append("\\n");
                else if (ch == '\r') sb.Append("\\r");
                else if (ch == '\t') sb.Append("\\t");
                else if (ch >= 0x20) sb.Append(ch);
            }
            return sb.ToString();
        }

        public string ToJson()
        {
            EnsureArrays();
            CultureInfo inv = CultureInfo.InvariantCulture;
            StringBuilder sb = new StringBuilder(512);
            sb.Append("{\n");
            sb.Append("  \"version\": ").Append(version.ToString(inv)).Append(",\n");
            sb.Append("  \"roundClears\": [");
            for (int i = 0; i < ROUND_COUNT; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(roundClears[i].ToString(inv));
            }
            sb.Append("],\n");
            sb.Append("  \"roundBestSec\": [");
            for (int i = 0; i < ROUND_COUNT; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(roundBestSec[i].ToString("0.###", inv));
            }
            sb.Append("],\n");
            sb.Append("  \"fullGauntletClears\": ").Append(fullGauntletClears.ToString(inv)).Append(",\n");
            sb.Append("  \"bestFullGauntletSec\": ").Append(bestFullGauntletSec.ToString("0.###", inv)).Append(",\n");
            sb.Append("  \"endingCanonUnlocked\": ").Append(endingCanonUnlocked ? "true" : "false").Append(",\n");
            sb.Append("  \"endingCanonCount\": ").Append(endingCanonCount.ToString(inv)).Append(",\n");
            sb.Append("  \"endingIfUnlocked\": ").Append(endingIfUnlocked ? "true" : "false").Append(",\n");
            sb.Append("  \"endingIfCount\": ").Append(endingIfCount.ToString(inv)).Append(",\n");
            sb.Append("  \"endingMarvelUnlocked\": ").Append(endingMarvelUnlocked ? "true" : "false").Append(",\n");
            sb.Append("  \"endingMarvelCount\": ").Append(endingMarvelCount.ToString(inv)).Append(",\n");
            sb.Append("  \"totalVictories\": ").Append(totalVictories.ToString(inv)).Append(",\n");
            sb.Append("  \"totalDefeats\": ").Append(totalDefeats.ToString(inv)).Append(",\n");
            sb.Append("  \"lastUpdatedUtc\": \"").Append(EscapeJsonString(lastUpdatedUtc)).Append("\"\n");
            sb.Append("}\n");
            return sb.ToString();
        }

        public static ShinjukuRecordData FromJson(string json)
        {
            ShinjukuRecordData data = new ShinjukuRecordData();
            if (string.IsNullOrEmpty(json)) return data;
            try
            {
                MiniJsonReader reader = new MiniJsonReader(json);
                object parsed = reader.ParseValue();
                Dictionary<string, object> obj = parsed as Dictionary<string, object>;
                if (obj == null) return data;

                data.version = GetInt(obj, "version", 1);
                data.fullGauntletClears = Math.Max(0, GetInt(obj, "fullGauntletClears", 0));
                data.bestFullGauntletSec = Math.Max(0f, GetFloat(obj, "bestFullGauntletSec", 0f));
                data.endingCanonUnlocked = GetBool(obj, "endingCanonUnlocked", false);
                data.endingCanonCount = Math.Max(0, GetInt(obj, "endingCanonCount", 0));
                data.endingIfUnlocked = GetBool(obj, "endingIfUnlocked", false);
                data.endingIfCount = Math.Max(0, GetInt(obj, "endingIfCount", 0));
                data.endingMarvelUnlocked = GetBool(obj, "endingMarvelUnlocked", false);
                data.endingMarvelCount = Math.Max(0, GetInt(obj, "endingMarvelCount", 0));
                data.totalVictories = Math.Max(0, GetInt(obj, "totalVictories", 0));
                data.totalDefeats = Math.Max(0, GetInt(obj, "totalDefeats", 0));
                data.lastUpdatedUtc = GetString(obj, "lastUpdatedUtc", "");

                object clearsObj;
                if (obj.TryGetValue("roundClears", out clearsObj))
                {
                    List<object> list = clearsObj as List<object>;
                    if (list != null)
                    {
                        int n = Math.Min(list.Count, ROUND_COUNT);
                        for (int i = 0; i < n; i++)
                            data.roundClears[i] = Math.Max(0, ToInt(list[i], 0));
                    }
                }
                object bestObj;
                if (obj.TryGetValue("roundBestSec", out bestObj))
                {
                    List<object> list = bestObj as List<object>;
                    if (list != null)
                    {
                        int n = Math.Min(list.Count, ROUND_COUNT);
                        for (int i = 0; i < n; i++)
                            data.roundBestSec[i] = Math.Max(0f, ToFloat(list[i], 0f));
                    }
                }
            }
            catch
            {
                return new ShinjukuRecordData();
            }
            data.EnsureArrays();
            return data;
        }

        private static int GetInt(Dictionary<string, object> obj, string key, int def)
        {
            object v;
            return obj.TryGetValue(key, out v) ? ToInt(v, def) : def;
        }

        private static float GetFloat(Dictionary<string, object> obj, string key, float def)
        {
            object v;
            return obj.TryGetValue(key, out v) ? ToFloat(v, def) : def;
        }

        private static bool GetBool(Dictionary<string, object> obj, string key, bool def)
        {
            object v;
            if (!obj.TryGetValue(key, out v) || v == null) return def;
            if (v is bool) return (bool)v;
            return def;
        }

        private static string GetString(Dictionary<string, object> obj, string key, string def)
        {
            object v;
            if (!obj.TryGetValue(key, out v) || v == null) return def;
            string s = v as string;
            return s != null ? s : def;
        }

        private static int ToInt(object v, int def)
        {
            if (v == null) return def;
            if (v is double) return (int)Math.Round((double)v);
            if (v is int) return (int)v;
            int res;
            if (int.TryParse(v.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out res)) return res;
            return def;
        }

        private static float ToFloat(object v, float def)
        {
            if (v == null) return def;
            if (v is double) return (float)(double)v;
            if (v is float) return (float)v;
            if (v is int) return (float)(int)v;
            float res;
            if (float.TryParse(v.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out res)) return res;
            return def;
        }

        private class MiniJsonReader
        {
            private readonly string _src;
            private int _pos;

            public MiniJsonReader(string src)
            {
                _src = src;
                _pos = 0;
            }

            private void SkipWs()
            {
                while (_pos < _src.Length)
                {
                    char c = _src[_pos];
                    if (c == ' ' || c == '\t' || c == '\r' || c == '\n') _pos++;
                    else break;
                }
            }

            public object ParseValue()
            {
                SkipWs();
                if (_pos >= _src.Length) return null;
                char c = _src[_pos];
                if (c == '{') return ParseObject();
                if (c == '[') return ParseArray();
                if (c == '"') return ParseString();
                if (c == 't' && MatchWord("true")) return true;
                if (c == 'f' && MatchWord("false")) return false;
                if (c == 'n' && MatchWord("null")) return null;
                if (c == '-' || (c >= '0' && c <= '9')) return ParseNumber();
                throw new FormatException("Unexpected token at " + _pos);
            }

            private bool MatchWord(string w)
            {
                if (_pos + w.Length > _src.Length) return false;
                for (int i = 0; i < w.Length; i++)
                    if (_src[_pos + i] != w[i]) return false;
                _pos += w.Length;
                return true;
            }

            private Dictionary<string, object> ParseObject()
            {
                Dictionary<string, object> map = new Dictionary<string, object>();
                _pos++; // '{'
                SkipWs();
                if (_pos < _src.Length && _src[_pos] == '}') { _pos++; return map; }
                while (_pos < _src.Length)
                {
                    SkipWs();
                    if (_pos >= _src.Length || _src[_pos] != '"') throw new FormatException("Expected string key");
                    string key = ParseString();
                    SkipWs();
                    if (_pos >= _src.Length || _src[_pos] != ':') throw new FormatException("Expected ':'");
                    _pos++;
                    object val = ParseValue();
                    map[key] = val;
                    SkipWs();
                    if (_pos < _src.Length && _src[_pos] == ',') { _pos++; continue; }
                    if (_pos < _src.Length && _src[_pos] == '}') { _pos++; return map; }
                    throw new FormatException("Expected ',' or '}'");
                }
                throw new FormatException("Unterminated object");
            }

            private List<object> ParseArray()
            {
                List<object> list = new List<object>();
                _pos++; // '['
                SkipWs();
                if (_pos < _src.Length && _src[_pos] == ']') { _pos++; return list; }
                while (_pos < _src.Length)
                {
                    list.Add(ParseValue());
                    SkipWs();
                    if (_pos < _src.Length && _src[_pos] == ',') { _pos++; continue; }
                    if (_pos < _src.Length && _src[_pos] == ']') { _pos++; return list; }
                    throw new FormatException("Expected ',' or ']'");
                }
                throw new FormatException("Unterminated array");
            }

            private string ParseString()
            {
                _pos++; // '"'
                StringBuilder sb = new StringBuilder();
                while (_pos < _src.Length)
                {
                    char c = _src[_pos++];
                    if (c == '"') return sb.ToString();
                    if (c == '\\')
                    {
                        if (_pos >= _src.Length) throw new FormatException("Bad escape");
                        char e = _src[_pos++];
                        if (e == '"' || e == '\\' || e == '/') sb.Append(e);
                        else if (e == 'n') sb.Append('\n');
                        else if (e == 'r') sb.Append('\r');
                        else if (e == 't') sb.Append('\t');
                        else if (e == 'b') sb.Append('\b');
                        else if (e == 'f') sb.Append('\f');
                        else if (e == 'u' && _pos + 4 <= _src.Length)
                        {
                            string hex = _src.Substring(_pos, 4);
                            _pos += 4;
                            int code;
                            if (int.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                                sb.Append((char)code);
                        }
                        else sb.Append(e);
                    }
                    else sb.Append(c);
                }
                throw new FormatException("Unterminated string");
            }

            private double ParseNumber()
            {
                int start = _pos;
                if (_src[_pos] == '-') _pos++;
                while (_pos < _src.Length)
                {
                    char c = _src[_pos];
                    if ((c >= '0' && c <= '9') || c == '.' || c == 'e' || c == 'E' || c == '+' || c == '-')
                        _pos++;
                    else break;
                }
                string token = _src.Substring(start, _pos - start);
                double val;
                if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out val))
                    throw new FormatException("Bad number: " + token);
                return val;
            }
        }
    }
}
