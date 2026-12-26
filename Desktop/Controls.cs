using System;

namespace Night
{
    // Automated checks feed the same menu and combat handlers as hardware input,
    // without injecting keys or moving the system pointer.
    static class Controls
    {
        public static int testKey = -1, testButton = -1;
        public static bool testFocus = true;
        public static Vec point = new Vec(-1, -1);
        public static bool Focused
        {
            get
            {
                return Entry.Headless ? testFocus : R.IsWindowFocused();
            }
        }
        public static bool Press(int key)
        {
            return Entry.Headless ? testKey == key : R.IsKeyPressed(key);
        }
        public static bool Down(int key)
        {
            return Entry.Headless ? testKey == key : R.IsKeyDown(key);
        }
        public static bool Click(int button)
        {
            return Entry.Headless ? testButton == button : R.IsMouseButtonPressed(button);
        }
        public static bool Held(int button)
        {
            return Entry.Headless ? testButton == button : R.IsMouseButtonDown(button);
        }
        public static int GetKey()
        {
            if (!Entry.Headless)
                return R.GetKeyPressed();
            int key = testKey;
            testKey = -1;
            return Math.Max(0, key);
        }
    }
}
