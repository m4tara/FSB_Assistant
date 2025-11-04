using System;
using System.Runtime.InteropServices;

namespace FSB_Assistant.Helpers
{
    [Flags]
    public enum ModKeys : uint
    {
        None = 0,
        Alt = 0x0001,
        Control = 0x0002,
        Shift = 0x0004,
        Win = 0x0008
    }

    public static class GlobalHotkeys
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        public static bool Register(IntPtr handle, int id, string hotkey)
        {
            ModKeys mods; uint vk;
            if (!ParseHotkey(hotkey, out mods, out vk)) return false;
            // на всякий случай снимем прежний с тем же id
            Unregister(handle, id);
            return RegisterHotKey(handle, id, (uint)mods, vk);
        }

        public static void Unregister(IntPtr handle, int id)
        {
            try { UnregisterHotKey(handle, id); } catch { /* ignore */ }
        }

        public static void UnregisterAll(IntPtr handle, params int[] ids)
        {
            if (ids == null) return;
            foreach (var id in ids) Unregister(handle, id);
        }

        // "Ctrl+Alt+F3" -> mods + vk
        public static bool ParseHotkey(string s, out ModKeys mods, out uint vk)
        {
            mods = ModKeys.None;
            vk = 0;

            if (string.IsNullOrWhiteSpace(s)) return false;
            var parts = s.Split('+');

            // последняя часть — основная клавиша
            string last = parts[parts.Length - 1].Trim();

            // модификаторы
            for (int i = 0; i < parts.Length - 1; i++)
            {
                string p = parts[i].Trim().ToLowerInvariant();
                if (p == "ctrl" || p == "control") mods |= ModKeys.Control;
                else if (p == "alt") mods |= ModKeys.Alt;
                else if (p == "shift") mods |= ModKeys.Shift;
                else if (p == "win" || p == "lwin" || p == "rwin") mods |= ModKeys.Win;
            }

            // основная клавиша
            vk = KeyStringToVk(last);
            return vk != 0;
        }

        private static uint KeyStringToVk(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return 0;
            key = key.Trim();

            // F-keys (F1..F24)
            if (key.Length >= 2 && (key[0] == 'F' || key[0] == 'f'))
            {
                int num;
                if (int.TryParse(key.Substring(1), out num) && num >= 1 && num <= 24)
                    return (uint)(0x70 + (num - 1)); // VK_F1=0x70
            }

            // NumX (Num0..Num9)
            if (key.StartsWith("Num", StringComparison.OrdinalIgnoreCase))
            {
                int n;
                if (int.TryParse(key.Substring(3), out n) && n >= 0 && n <= 9)
                    return (uint)(0x60 + n); // VK_NUMPAD0=0x60
            }

            // цифры '0'..'9'
            int d;
            if (int.TryParse(key, out d) && d >= 0 && d <= 9)
                return (uint)(0x30 + d); // '0'..'9'

            // буквы A..Z
            if (key.Length == 1)
            {
                char c = char.ToUpperInvariant(key[0]);
                if (c >= 'A' && c <= 'Z') return (uint)c; // 'A'..'Z'
            }

            // спецклавиши
            switch (key.ToLowerInvariant())
            {
                case "tab": return 0x09;
                case "space": return 0x20;
                case "enter": return 0x0D;
                case "backspace": return 0x08;
                case "delete": return 0x2E;
                case "insert": return 0x2D;
                case "home": return 0x24;
                case "end": return 0x23;
                case "pageup": return 0x21;
                case "pagedown": return 0x22;
                case "up": return 0x26;
                case "down": return 0x28;
                case "left": return 0x25;
                case "right": return 0x27;
                case "+": return 0xBB;
                case "-": return 0xBD;
                case ",": return 0xBC;
                case ".": return 0xBE;
                case ";": return 0xBA;
                case "/": return 0xBF;
                case "`": return 0xC0;
                case "[": return 0xDB;
                case "\\": return 0xDC;
                case "]": return 0xDD;
                case "'": return 0xDE;
            }

            return 0;
        }
    }
}
