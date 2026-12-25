// Persistent custom keybindings (separate 1P & 3P profiles) + mouse sensitivity manager.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WarGod.Runtime
{
    public enum KeyAction
    {
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Jump,
        Attack,
        Heavy,
        Dash,
        Parry,
        Heal,
        LockOn,
        Whirl,
        Rise,
        Wave,
        Ult,
        Summon,
        CamLeft,
        CamRight,
        CamToggle,
        MusicToggle,
        WeaponTransform
    }

    public class KeybindManager
    {
        private const string PREF_FP_PREFIX = "wgb_kb_fp_";
        private const string PREF_TP_PREFIX = "wgb_kb_tp_";
        private const string PREF_MOUSE_SENS = "wgb_mouse_sens";
        private const string PREF_INVERT_X = "wgb_invert_x";
        private const string PREF_INVERT_Y = "wgb_invert_y";

        private readonly Dictionary<KeyAction, KeyCode> _fp = new Dictionary<KeyAction, KeyCode>();
        private readonly Dictionary<KeyAction, KeyCode> _tp = new Dictionary<KeyAction, KeyCode>();

        public float mouseSensitivity = 1f;
        public bool invertMouseX = false;
        public bool invertMouseY = false;

        public static readonly KeyAction[] FpActions = new[]
        {
            KeyAction.MoveUp,
            KeyAction.MoveDown,
            KeyAction.MoveLeft,
            KeyAction.MoveRight,
            KeyAction.Jump,
            KeyAction.Attack,
            KeyAction.Heavy,
            KeyAction.Dash,
            KeyAction.Parry,
            KeyAction.Heal,
            KeyAction.LockOn,
            KeyAction.Whirl,
            KeyAction.Rise,
            KeyAction.Wave,
            KeyAction.Ult,
            KeyAction.Summon,
            KeyAction.WeaponTransform,
            KeyAction.CamToggle,
            KeyAction.MusicToggle
        };

        public static readonly KeyAction[] TpActions = new[]
        {
            KeyAction.MoveUp,
            KeyAction.MoveDown,
            KeyAction.MoveLeft,
            KeyAction.MoveRight,
            KeyAction.Jump,
            KeyAction.Attack,
            KeyAction.Heavy,
            KeyAction.Dash,
            KeyAction.Parry,
            KeyAction.Heal,
            KeyAction.LockOn,
            KeyAction.Whirl,
            KeyAction.Rise,
            KeyAction.Wave,
            KeyAction.Ult,
            KeyAction.Summon,
            KeyAction.WeaponTransform,
            KeyAction.CamLeft,
            KeyAction.CamRight,
            KeyAction.CamToggle,
            KeyAction.MusicToggle
        };

        // Escape is intentionally excluded so menus remain reachable.
        public static readonly KeyCode[] CapturableKeys = new[]
        {
            KeyCode.Mouse0, KeyCode.Mouse1, KeyCode.Mouse2, KeyCode.Mouse3, KeyCode.Mouse4,
            KeyCode.A, KeyCode.B, KeyCode.C, KeyCode.D, KeyCode.E, KeyCode.F, KeyCode.G, KeyCode.H, KeyCode.I,
            KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.M, KeyCode.N, KeyCode.O, KeyCode.P, KeyCode.Q, KeyCode.R,
            KeyCode.S, KeyCode.T, KeyCode.U, KeyCode.V, KeyCode.W, KeyCode.X, KeyCode.Y, KeyCode.Z,
            KeyCode.Alpha0, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4,
            KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9,
            KeyCode.Keypad0, KeyCode.Keypad1, KeyCode.Keypad2, KeyCode.Keypad3, KeyCode.Keypad4,
            KeyCode.Keypad5, KeyCode.Keypad6, KeyCode.Keypad7, KeyCode.Keypad8, KeyCode.Keypad9,
            KeyCode.F1, KeyCode.F2, KeyCode.F3, KeyCode.F4, KeyCode.F5, KeyCode.F6,
            KeyCode.F7, KeyCode.F8, KeyCode.F9, KeyCode.F10, KeyCode.F11, KeyCode.F12,
            KeyCode.Space, KeyCode.Tab, KeyCode.Return, KeyCode.Backspace,
            KeyCode.LeftShift, KeyCode.RightShift,
            KeyCode.LeftControl, KeyCode.RightControl,
            KeyCode.LeftAlt, KeyCode.RightAlt,
            KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow,
            KeyCode.Minus, KeyCode.Equals, KeyCode.LeftBracket, KeyCode.RightBracket,
            KeyCode.Backslash, KeyCode.Semicolon, KeyCode.Quote, KeyCode.Comma, KeyCode.Period,
            KeyCode.Slash, KeyCode.BackQuote,
            KeyCode.Insert, KeyCode.Delete, KeyCode.Home, KeyCode.End, KeyCode.PageUp, KeyCode.PageDown
        };

        public KeybindManager()
        {
            ApplyDefaults(_fp, true);
            ApplyDefaults(_tp, false);
        }

        private static void ApplyDefaults(Dictionary<KeyAction, KeyCode> map, bool fps)
        {
            map.Clear();
            map[KeyAction.MoveUp] = KeyCode.W;
            map[KeyAction.MoveDown] = KeyCode.S;
            map[KeyAction.MoveLeft] = KeyCode.A;
            map[KeyAction.MoveRight] = KeyCode.D;
            map[KeyAction.Jump] = KeyCode.Space;
            map[KeyAction.Parry] = KeyCode.G;
            map[KeyAction.Heal] = KeyCode.H;
            map[KeyAction.LockOn] = KeyCode.Tab;
            map[KeyAction.Ult] = KeyCode.R;
            map[KeyAction.Summon] = KeyCode.C;
            map[KeyAction.WeaponTransform] = KeyCode.X;
            map[KeyAction.CamToggle] = KeyCode.V;
            map[KeyAction.MusicToggle] = KeyCode.M;

            if (fps)
            {
                map[KeyAction.Attack] = KeyCode.Mouse0;
                map[KeyAction.Heavy] = KeyCode.Mouse1;
                map[KeyAction.Dash] = KeyCode.LeftShift;
                map[KeyAction.Whirl] = KeyCode.Q;
                map[KeyAction.Rise] = KeyCode.E;
                map[KeyAction.Wave] = KeyCode.F;
                map[KeyAction.CamLeft] = KeyCode.None;
                map[KeyAction.CamRight] = KeyCode.None;
            }
            else
            {
                map[KeyAction.Attack] = KeyCode.J;
                map[KeyAction.Heavy] = KeyCode.K;
                map[KeyAction.Dash] = KeyCode.L;
                map[KeyAction.Whirl] = KeyCode.U;
                map[KeyAction.Rise] = KeyCode.I;
                map[KeyAction.Wave] = KeyCode.O;
                map[KeyAction.CamLeft] = KeyCode.Q;
                map[KeyAction.CamRight] = KeyCode.E;
            }
        }

        public static KeyAction[] GetEditableActions(bool fps)
        {
            return fps ? FpActions : TpActions;
        }

        private Dictionary<KeyAction, KeyCode> GetMap(bool fps)
        {
            return fps ? _fp : _tp;
        }

        public void Load()
        {
            ApplyDefaults(_fp, true);
            ApplyDefaults(_tp, false);

            for (int i = 0; i < FpActions.Length; i++)
            {
                KeyAction a = FpActions[i];
                string key = PREF_FP_PREFIX + a;
                if (PlayerPrefs.HasKey(key))
                {
                    int raw = PlayerPrefs.GetInt(key);
                    if (Enum.IsDefined(typeof(KeyCode), raw) && raw != (int)KeyCode.Escape)
                        _fp[a] = (KeyCode)raw;
                }
            }
            for (int i = 0; i < TpActions.Length; i++)
            {
                KeyAction a = TpActions[i];
                string key = PREF_TP_PREFIX + a;
                if (PlayerPrefs.HasKey(key))
                {
                    int raw = PlayerPrefs.GetInt(key);
                    if (Enum.IsDefined(typeof(KeyCode), raw) && raw != (int)KeyCode.Escape)
                        _tp[a] = (KeyCode)raw;
                }
            }
            mouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(PREF_MOUSE_SENS, 1f), 0.3f, 2.5f);
            invertMouseX = PlayerPrefs.GetInt(PREF_INVERT_X, 0) != 0;
            invertMouseY = PlayerPrefs.GetInt(PREF_INVERT_Y, 0) != 0;
        }

        public void Save()
        {
            for (int i = 0; i < FpActions.Length; i++)
            {
                KeyAction a = FpActions[i];
                PlayerPrefs.SetInt(PREF_FP_PREFIX + a, (int)_fp[a]);
            }
            for (int i = 0; i < TpActions.Length; i++)
            {
                KeyAction a = TpActions[i];
                PlayerPrefs.SetInt(PREF_TP_PREFIX + a, (int)_tp[a]);
            }
            PlayerPrefs.SetFloat(PREF_MOUSE_SENS, mouseSensitivity);
            PlayerPrefs.SetInt(PREF_INVERT_X, invertMouseX ? 1 : 0);
            PlayerPrefs.SetInt(PREF_INVERT_Y, invertMouseY ? 1 : 0);
            PlayerPrefs.Save();
        }

        public KeyCode Get(bool fps, KeyAction a)
        {
            Dictionary<KeyAction, KeyCode> map = GetMap(fps);
            KeyCode k;
            return map.TryGetValue(a, out k) ? k : KeyCode.None;
        }

        public bool GetKey(bool fps, KeyAction a)
        {
            KeyCode k = Get(fps, a);
            return k != KeyCode.None && Input.GetKey(k);
        }

        public bool GetKeyDown(bool fps, KeyAction a)
        {
            KeyCode k = Get(fps, a);
            return k != KeyCode.None && Input.GetKeyDown(k);
        }

        public bool IsKeyUsedInProfile(bool fps, KeyCode k)
        {
            if (k == KeyCode.None) return false;
            KeyAction[] actions = GetEditableActions(fps);
            Dictionary<KeyAction, KeyCode> map = GetMap(fps);
            for (int i = 0; i < actions.Length; i++)
            {
                KeyCode bound;
                if (map.TryGetValue(actions[i], out bound) && bound == k)
                    return true;
            }
            return false;
        }

        public KeyAction? SetWithSwap(bool fps, KeyAction action, KeyCode newKey)
        {
            if (newKey == KeyCode.Escape || newKey == KeyCode.None) return null;
            Dictionary<KeyAction, KeyCode> map = GetMap(fps);
            KeyAction[] actions = GetEditableActions(fps);
            KeyCode oldKey = Get(fps, action);
            KeyAction? swapped = null;

            for (int i = 0; i < actions.Length; i++)
            {
                KeyAction other = actions[i];
                if (other == action) continue;
                if (map[other] == newKey)
                {
                    map[other] = oldKey;
                    swapped = other;
                    break;
                }
            }

            map[action] = newKey;
            Save();
            return swapped;
        }

        public void ResetProfile(bool fps)
        {
            ApplyDefaults(GetMap(fps), fps);
            if (fps)
            {
                mouseSensitivity = 1f;
                invertMouseX = false;
                invertMouseY = false;
            }
            Save();
        }

        public void SetMouseSensitivity(float v)
        {
            mouseSensitivity = Mathf.Clamp(v, 0.3f, 2.5f);
            PlayerPrefs.SetFloat(PREF_MOUSE_SENS, mouseSensitivity);
            PlayerPrefs.Save();
        }

        public void SetInvertMouse(bool invX, bool invY)
        {
            invertMouseX = invX;
            invertMouseY = invY;
            PlayerPrefs.SetInt(PREF_INVERT_X, invertMouseX ? 1 : 0);
            PlayerPrefs.SetInt(PREF_INVERT_Y, invertMouseY ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static string GetActionLabel(KeyAction a)
        {
            switch (a)
            {
                case KeyAction.MoveUp: return "前移";
                case KeyAction.MoveDown: return "后移";
                case KeyAction.MoveLeft: return "左移";
                case KeyAction.MoveRight: return "右移";
                case KeyAction.Jump: return "跳跃";
                case KeyAction.Attack: return "轻斩 / 连斩";
                case KeyAction.Heavy: return "重斩";
                case KeyAction.Dash: return "闪避 / 翻滚";
                case KeyAction.Parry: return "枪反";
                case KeyAction.Heal: return "血瓶回血";
                case KeyAction.LockOn: return "目标锁定";
                case KeyAction.Whirl: return "旋风斩";
                case KeyAction.Rise: return "升龙斩";
                case KeyAction.Wave: return "剑气波";
                case KeyAction.Ult: return "战神之怒(大招)";
                case KeyAction.Summon: return "召唤援军";
                case KeyAction.CamLeft: return "镜头左转";
                case KeyAction.CamRight: return "镜头右转";
                case KeyAction.CamToggle: return "切换视角";
                case KeyAction.MusicToggle: return "音乐开关";
                case KeyAction.WeaponTransform: return "武器变形(巨剑/血刃)";
                default: return a.ToString();
            }
        }

        public static string FormatKey(KeyCode k, bool shortForm = false)
        {
            if (k == KeyCode.None) return "未绑定";
            switch (k)
            {
                case KeyCode.Mouse0: return shortForm ? "左键" : "鼠标左键";
                case KeyCode.Mouse1: return shortForm ? "右键" : "鼠标右键";
                case KeyCode.Mouse2: return shortForm ? "中键" : "鼠标中键";
                case KeyCode.Mouse3: return "侧键1";
                case KeyCode.Mouse4: return "侧键2";
                case KeyCode.Space: return "空格";
                case KeyCode.Tab: return "Tab";
                case KeyCode.Return: return "Enter";
                case KeyCode.Backspace: return "退格";
                case KeyCode.LeftShift: return "Shift";
                case KeyCode.RightShift: return "右Shift";
                case KeyCode.LeftControl: return "Ctrl";
                case KeyCode.RightControl: return "右Ctrl";
                case KeyCode.LeftAlt: return "Alt";
                case KeyCode.RightAlt: return "右Alt";
                case KeyCode.UpArrow: return "↑";
                case KeyCode.DownArrow: return "↓";
                case KeyCode.LeftArrow: return "←";
                case KeyCode.RightArrow: return "→";
                case KeyCode.Minus: return "-";
                case KeyCode.Equals: return "=";
                case KeyCode.LeftBracket: return "[";
                case KeyCode.RightBracket: return "]";
                case KeyCode.Backslash: return "\\";
                case KeyCode.Semicolon: return ";";
                case KeyCode.Quote: return "'";
                case KeyCode.Comma: return ",";
                case KeyCode.Period: return ".";
                case KeyCode.Slash: return "/";
                case KeyCode.BackQuote: return "`";
                case KeyCode.Insert: return "Ins";
                case KeyCode.Delete: return "Del";
                case KeyCode.Home: return "Home";
                case KeyCode.End: return "End";
                case KeyCode.PageUp: return "PgUp";
                case KeyCode.PageDown: return "PgDn";
                case KeyCode.Alpha0: return "0";
                case KeyCode.Alpha1: return "1";
                case KeyCode.Alpha2: return "2";
                case KeyCode.Alpha3: return "3";
                case KeyCode.Alpha4: return "4";
                case KeyCode.Alpha5: return "5";
                case KeyCode.Alpha6: return "6";
                case KeyCode.Alpha7: return "7";
                case KeyCode.Alpha8: return "8";
                case KeyCode.Alpha9: return "9";
                case KeyCode.Keypad0: return "小0";
                case KeyCode.Keypad1: return "小1";
                case KeyCode.Keypad2: return "小2";
                case KeyCode.Keypad3: return "小3";
                case KeyCode.Keypad4: return "小4";
                case KeyCode.Keypad5: return "小5";
                case KeyCode.Keypad6: return "小6";
                case KeyCode.Keypad7: return "小7";
                case KeyCode.Keypad8: return "小8";
                case KeyCode.Keypad9: return "小9";
                default: return k.ToString();
            }
        }
    }
}
