// Unified Shinjuku Showdown keybinding & Xbox/XInput gamepad manager.
// All UnityEngine.Input calls in the game are centralized here so ShinjukuController has zero hardcoded Input calls.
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
        Dismantle,
        Cleave,
        Dash,
        Fuga,
        Domain,
        TenShadows,
        Rct,
        WorldSlashZ,
        Hwb,
        WorldSlashConfirm,
        LockOn,
        CamToggle,
        Pause,
        Trial1,
        Trial2,
        Trial3
    }

    public class KeybindManager
    {
        private const string PREF_KB_PREFIX = "jjk_kb_";
        private const string PREF_MOUSE_SENS = "wgb_mouse_sens";
        private const string PREF_GP_SENS = "jjk_gp_sens";
        private const string PREF_INVERT_X = "wgb_invert_x";
        private const string PREF_INVERT_Y = "wgb_invert_y";

        private readonly Dictionary<KeyAction, KeyCode> _map = new Dictionary<KeyAction, KeyCode>();
        private readonly HashSet<string> _missingAxes = new HashSet<string>();

        public float mouseSensitivity = 1f;
        public float gamepadSensitivity = 1f;
        public bool invertMouseX = false;
        public bool invertMouseY = false;
        public bool LastInputWasGamepad { get; private set; }

        // Per-frame gamepad axis states & previous-frame values for clean rising-edge detection
        private float _curMoveX, _curMoveY;
        private float _curLookX, _curLookY;
        private float _curDpadX, _curDpadY, _prevDpadX, _prevDpadY;
        private float _curLt, _curRt, _prevLt, _prevRt;

        public static readonly KeyAction[] AllActions = new[]
        {
            KeyAction.MoveUp,
            KeyAction.MoveDown,
            KeyAction.MoveLeft,
            KeyAction.MoveRight,
            KeyAction.Dismantle,
            KeyAction.Cleave,
            KeyAction.Dash,
            KeyAction.Fuga,
            KeyAction.Domain,
            KeyAction.TenShadows,
            KeyAction.Rct,
            KeyAction.WorldSlashZ,
            KeyAction.Hwb,
            KeyAction.WorldSlashConfirm,
            KeyAction.LockOn,
            KeyAction.CamToggle,
            KeyAction.Pause,
            KeyAction.Trial1,
            KeyAction.Trial2,
            KeyAction.Trial3
        };

        // 15 primary bindings exposed in the Settings -> Custom Keybinds modal
        public static readonly KeyAction[] EditableActions = new[]
        {
            KeyAction.MoveUp,
            KeyAction.MoveDown,
            KeyAction.MoveLeft,
            KeyAction.MoveRight,
            KeyAction.Dismantle,
            KeyAction.Cleave,
            KeyAction.Dash,
            KeyAction.Fuga,
            KeyAction.Domain,
            KeyAction.TenShadows,
            KeyAction.Rct,
            KeyAction.WorldSlashZ,
            KeyAction.Hwb,
            KeyAction.LockOn,
            KeyAction.CamToggle
        };

        // Escape is intentionally excluded from capture so menus remain reachable.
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
            KeyCode.Slash, KeyCode.BackQuote
        };

        public KeybindManager()
        {
            ApplyDefaults();
        }

        private void ApplyDefaults()
        {
            _map.Clear();
            _map[KeyAction.MoveUp] = KeyCode.W;
            _map[KeyAction.MoveDown] = KeyCode.S;
            _map[KeyAction.MoveLeft] = KeyCode.A;
            _map[KeyAction.MoveRight] = KeyCode.D;
            _map[KeyAction.Dismantle] = KeyCode.Mouse0;
            _map[KeyAction.Cleave] = KeyCode.Mouse1;
            _map[KeyAction.Dash] = KeyCode.LeftShift;
            _map[KeyAction.Fuga] = KeyCode.E;
            _map[KeyAction.Domain] = KeyCode.Q;
            _map[KeyAction.TenShadows] = KeyCode.C;
            _map[KeyAction.Rct] = KeyCode.F;
            _map[KeyAction.WorldSlashZ] = KeyCode.Z;
            _map[KeyAction.Hwb] = KeyCode.X;
            _map[KeyAction.WorldSlashConfirm] = KeyCode.R;
            _map[KeyAction.LockOn] = KeyCode.Tab;
            _map[KeyAction.CamToggle] = KeyCode.V;
            _map[KeyAction.Pause] = KeyCode.P;
            _map[KeyAction.Trial1] = KeyCode.Alpha1;
            _map[KeyAction.Trial2] = KeyCode.Alpha2;
            _map[KeyAction.Trial3] = KeyCode.Alpha3;
        }

        public void Load()
        {
            ApplyDefaults();
            for (int i = 0; i < AllActions.Length; i++)
            {
                KeyAction a = AllActions[i];
                string prefKey = PREF_KB_PREFIX + a;
                if (PlayerPrefs.HasKey(prefKey))
                {
                    int raw = PlayerPrefs.GetInt(prefKey);
                    if (Enum.IsDefined(typeof(KeyCode), raw) && raw != (int)KeyCode.Escape)
                        _map[a] = (KeyCode)raw;
                }
            }
            mouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(PREF_MOUSE_SENS, 1f), 0.3f, 2.5f);
            gamepadSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(PREF_GP_SENS, 1f), 0.3f, 2.5f);
            invertMouseX = PlayerPrefs.GetInt(PREF_INVERT_X, 0) != 0;
            invertMouseY = PlayerPrefs.GetInt(PREF_INVERT_Y, 0) != 0;
        }

        public void Save()
        {
            for (int i = 0; i < AllActions.Length; i++)
            {
                KeyAction a = AllActions[i];
                PlayerPrefs.SetInt(PREF_KB_PREFIX + a, (int)_map[a]);
            }
            PlayerPrefs.SetFloat(PREF_MOUSE_SENS, mouseSensitivity);
            PlayerPrefs.SetFloat(PREF_GP_SENS, gamepadSensitivity);
            PlayerPrefs.SetInt(PREF_INVERT_X, invertMouseX ? 1 : 0);
            PlayerPrefs.SetInt(PREF_INVERT_Y, invertMouseY ? 1 : 0);
            PlayerPrefs.Save();
        }

        public KeyCode Get(KeyAction a)
        {
            KeyCode k;
            return _map.TryGetValue(a, out k) ? k : KeyCode.None;
        }

        public KeyAction? SetBinding(KeyAction action, KeyCode newKey)
        {
            if (newKey == KeyCode.Escape || newKey == KeyCode.None) return null;
            KeyCode oldKey = Get(action);
            KeyAction? swapped = null;
            for (int i = 0; i < EditableActions.Length; i++)
            {
                KeyAction other = EditableActions[i];
                if (other == action) continue;
                if (Get(other) == newKey)
                {
                    _map[other] = oldKey;
                    swapped = other;
                    break;
                }
            }
            _map[action] = newKey;
            Save();
            return swapped;
        }

        public void ResetDefaults()
        {
            ApplyDefaults();
            Save();
        }

        public void SetMouseSensitivity(float v)
        {
            mouseSensitivity = Mathf.Clamp(v, 0.3f, 2.5f);
            PlayerPrefs.SetFloat(PREF_MOUSE_SENS, mouseSensitivity);
            PlayerPrefs.Save();
        }

        public void SetGamepadSensitivity(float v)
        {
            gamepadSensitivity = Mathf.Clamp(v, 0.3f, 2.5f);
            PlayerPrefs.SetFloat(PREF_GP_SENS, gamepadSensitivity);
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

        private float SafeGetAxis(string axisName)
        {
            if (_missingAxes.Contains(axisName)) return 0f;
            try
            {
                return Input.GetAxisRaw(axisName);
            }
            catch (ArgumentException)
            {
                _missingAxes.Add(axisName);
                return 0f;
            }
        }

        private float SafeGetMouseAxis(string axisName)
        {
            if (_missingAxes.Contains(axisName)) return 0f;
            try
            {
                return Input.GetAxis(axisName);
            }
            catch (ArgumentException)
            {
                _missingAxes.Add(axisName);
                return 0f;
            }
        }

        // Must be called once per Unity Update frame before querying actions.
        public void UpdateFrameState()
        {
            _prevDpadX = _curDpadX;
            _prevDpadY = _curDpadY;
            _prevLt = _curLt;
            _prevRt = _curRt;

            // Left stick (Horizontal / Vertical joystick axes share names with keyboard in InputManager,
            // so only treat stick as gamepad when a controller is connected and no keyboard move key is held)
            bool hasPad = HasConnectedGamepad();
            if (hasPad)
            {
                float hx = SafeGetAxis("Horizontal");
                float hy = SafeGetAxis("Vertical");
                bool kbMove = IsBoundKey(KeyAction.MoveLeft) || IsBoundKey(KeyAction.MoveRight)
                    || IsBoundKey(KeyAction.MoveUp) || IsBoundKey(KeyAction.MoveDown)
                    || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow)
                    || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);
                _curMoveX = kbMove ? 0f : hx;
                _curMoveY = kbMove ? 0f : hy;
                _curLookX = SafeGetAxis("GamepadLookX");
                _curLookY = SafeGetAxis("GamepadLookY");
                _curDpadX = SafeGetAxis("GamepadDpadX");
                _curDpadY = SafeGetAxis("GamepadDpadY");
                _curLt = SafeGetAxis("GamepadLT");
                _curRt = SafeGetAxis("GamepadRT");

                bool padActive = Mathf.Abs(_curMoveX) > 0.30f || Mathf.Abs(_curMoveY) > 0.30f
                    || Mathf.Abs(_curLookX) > 0.25f || Mathf.Abs(_curLookY) > 0.25f
                    || Mathf.Abs(_curDpadX) > 0.45f || Mathf.Abs(_curDpadY) > 0.45f
                    || _curLt > 0.35f || _curRt > 0.35f
                    || AnyGamepadButtonDown();
                if (padActive) LastInputWasGamepad = true;
            }
            else
            {
                _curMoveX = _curMoveY = _curLookX = _curLookY = 0f;
                _curDpadX = _curDpadY = _curLt = _curRt = 0f;
            }

            if (Input.anyKeyDown && !AnyGamepadButtonDown())
                LastInputWasGamepad = false;
            else if (Mathf.Abs(SafeGetMouseAxis("Mouse X")) > 0.2f || Mathf.Abs(SafeGetMouseAxis("Mouse Y")) > 0.2f)
                LastInputWasGamepad = false;
        }

        private static bool AnyGamepadButtonDown()
        {
            for (int i = 0; i <= 9; i++)
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.JoystickButton0 + i)))
                    return true;
            return false;
        }

        public bool HasConnectedGamepad()
        {
            return !string.IsNullOrEmpty(GetConnectedGamepadName());
        }

        public string GetConnectedGamepadName()
        {
            try
            {
                string[] names = Input.GetJoystickNames();
                if (names != null)
                {
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(names[i]) && names[i].Trim().Length > 0)
                            return names[i].Trim();
                    }
                }
            }
            catch { }
            return "";
        }

        private bool IsBoundKey(KeyAction a)
        {
            KeyCode k = Get(a);
            return k != KeyCode.None && Input.GetKey(k);
        }

        private bool IsBoundKeyDown(KeyAction a)
        {
            KeyCode k = Get(a);
            return k != KeyCode.None && Input.GetKeyDown(k);
        }

        // Movement (WASD / custom keys + Arrow keys + Gamepad Left Stick)
        public bool IsMoveUp() { return IsBoundKey(KeyAction.MoveUp) || Input.GetKey(KeyCode.UpArrow) || _curMoveY > 0.30f; }
        public bool IsMoveDown() { return IsBoundKey(KeyAction.MoveDown) || Input.GetKey(KeyCode.DownArrow) || _curMoveY < -0.30f; }
        public bool IsMoveLeft() { return IsBoundKey(KeyAction.MoveLeft) || Input.GetKey(KeyCode.LeftArrow) || _curMoveX < -0.30f; }
        public bool IsMoveRight() { return IsBoundKey(KeyAction.MoveRight) || Input.GetKey(KeyCode.RightArrow) || _curMoveX > 0.30f; }

        // Combat actions (Keyboard/Mouse + Xbox/XInput Gamepad)
        public bool IsDismantleHeld()
        {
            return IsBoundKey(KeyAction.Dismantle) || Input.GetKey(KeyCode.JoystickButton5) || _curRt > 0.45f;
        }

        public bool IsCleaveDown()
        {
            bool ltEdge = _curLt > 0.45f && _prevLt <= 0.45f;
            return IsBoundKeyDown(KeyAction.Cleave) || ltEdge || Input.GetKeyDown(KeyCode.JoystickButton3);
        }

        public bool IsDashDown()
        {
            return IsBoundKeyDown(KeyAction.Dash) || Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.JoystickButton1);
        }

        public bool IsDashHeld()
        {
            return IsBoundKey(KeyAction.Dash) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.JoystickButton1);
        }

        public bool IsFugaDown()
        {
            return IsBoundKeyDown(KeyAction.Fuga) || Input.GetKeyDown(KeyCode.JoystickButton4);
        }

        public bool IsDomainDown()
        {
            bool dpadUp = _curDpadY > 0.50f && _prevDpadY <= 0.50f;
            return IsBoundKeyDown(KeyAction.Domain) || dpadUp;
        }

        public bool IsTenShadowsDown()
        {
            bool dpadLeft = _curDpadX < -0.50f && _prevDpadX >= -0.50f;
            return IsBoundKeyDown(KeyAction.TenShadows) || dpadLeft;
        }

        public bool IsRctDown()
        {
            return IsBoundKeyDown(KeyAction.Rct) || Input.GetKeyDown(KeyCode.JoystickButton2);
        }

        public bool IsWorldSlashZDown()
        {
            bool dpadRight = _curDpadX > 0.50f && _prevDpadX <= 0.50f;
            return IsBoundKeyDown(KeyAction.WorldSlashZ) || dpadRight;
        }

        public bool IsHwbDown()
        {
            bool dpadDown = _curDpadY < -0.50f && _prevDpadY >= -0.50f;
            return IsBoundKeyDown(KeyAction.Hwb) || dpadDown || Input.GetKeyDown(KeyCode.JoystickButton8);
        }

        public bool IsLockOnDown()
        {
            return IsBoundKeyDown(KeyAction.LockOn) || Input.GetKeyDown(KeyCode.JoystickButton9);
        }

        public bool IsConfirmOrSkipDown()
        {
            return IsBoundKeyDown(KeyAction.WorldSlashConfirm) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0);
        }

        public bool IsCamToggleDown()
        {
            return IsBoundKeyDown(KeyAction.CamToggle) || Input.GetKeyDown(KeyCode.JoystickButton6);
        }

        public bool IsPauseDown()
        {
            return Input.GetKeyDown(KeyCode.Escape) || IsBoundKeyDown(KeyAction.Pause) || Input.GetKeyDown(KeyCode.JoystickButton7);
        }

        public bool IsEscapeOrBackDown()
        {
            return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton1);
        }

        public bool IsPrimaryMouseClickDown()
        {
            return Input.GetMouseButtonDown(0);
        }

        public int GetTrialChoiceDown()
        {
            if (IsBoundKeyDown(KeyAction.Trial1) || Input.GetKeyDown(KeyCode.Keypad1) || Input.GetKeyDown(KeyCode.JoystickButton2)) return 0;
            if (IsBoundKeyDown(KeyAction.Trial2) || Input.GetKeyDown(KeyCode.Keypad2) || Input.GetKeyDown(KeyCode.JoystickButton3)) return 1;
            if (IsBoundKeyDown(KeyAction.Trial3) || Input.GetKeyDown(KeyCode.Keypad3) || Input.GetKeyDown(KeyCode.JoystickButton1)) return 2;
            return -1;
        }

        public Vector2 GetLookDelta(float dt, bool mouseLocked)
        {
            float xSign = invertMouseX ? -1f : 1f;
            float ySign = invertMouseY ? -1f : 1f;
            float dYaw = 0f;
            float dPitch = 0f;

            if (mouseLocked)
            {
                dYaw += SafeGetMouseAxis("Mouse X") * 0.08f * mouseSensitivity * xSign;
                dPitch += SafeGetMouseAxis("Mouse Y") * 0.05f * mouseSensitivity * ySign;
            }
            if (Mathf.Abs(_curLookX) > 0.18f)
                dYaw += _curLookX * 2.6f * gamepadSensitivity * dt * xSign;
            if (Mathf.Abs(_curLookY) > 0.18f)
                dPitch += _curLookY * 1.9f * gamepadSensitivity * dt * ySign;

            return new Vector2(dYaw, dPitch);
        }

        public bool TryCaptureRebindKey(out KeyCode captured)
        {
            for (int i = 0; i < CapturableKeys.Length; i++)
            {
                if (Input.GetKeyDown(CapturableKeys[i]))
                {
                    captured = CapturableKeys[i];
                    return true;
                }
            }
            captured = KeyCode.None;
            return false;
        }

        public string FormatActionShort(KeyAction a)
        {
            if (LastInputWasGamepad)
            {
                switch (a)
                {
                    case KeyAction.Dismantle: return "RB/RT";
                    case KeyAction.Cleave: return "LT/Y";
                    case KeyAction.Dash: return "B";
                    case KeyAction.Fuga: return "LB";
                    case KeyAction.Domain: return "十字↑";
                    case KeyAction.TenShadows: return "十字←";
                    case KeyAction.Rct: return "X";
                    case KeyAction.WorldSlashZ: return "十字→";
                    case KeyAction.Hwb: return "十字↓";
                    case KeyAction.WorldSlashConfirm: return "A";
                    case KeyAction.LockOn: return "R3";
                    case KeyAction.CamToggle: return "View";
                    case KeyAction.Pause: return "Menu";
                }
            }
            return FormatKey(Get(a), true);
        }

        public static string GetActionLabel(KeyAction a)
        {
            switch (a)
            {
                case KeyAction.MoveUp: return "前移";
                case KeyAction.MoveDown: return "后移";
                case KeyAction.MoveLeft: return "左移";
                case KeyAction.MoveRight: return "右移";
                case KeyAction.Dismantle: return "解 / 红肠";
                case KeyAction.Cleave: return "捌 / 蜘蛛丝";
                case KeyAction.Dash: return "闪避 / 攀梯";
                case KeyAction.Fuga: return "灶「开」 / 砸口";
                case KeyAction.Domain: return "伏魔御厨子 / 凄惨庭";
                case KeyAction.TenShadows: return "十种影法术 / 蚁人";
                case KeyAction.Rct: return "反转术式 / MJ！";
                case KeyAction.WorldSlashZ: return "世界斩";
                case KeyAction.Hwb: return "弥虚葛笼";
                case KeyAction.WorldSlashConfirm: return "空间斩 / 跳过";
                case KeyAction.LockOn: return "锁定目标";
                case KeyAction.CamToggle: return "切换视角";
                case KeyAction.Pause: return "暂停菜单";
                case KeyAction.Trial1: return "法庭选项 1";
                case KeyAction.Trial2: return "法庭选项 2";
                case KeyAction.Trial3: return "法庭选项 3";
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
