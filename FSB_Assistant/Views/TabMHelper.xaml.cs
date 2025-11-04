using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

namespace FSB_Assistant.Views
{
    public partial class TabMHelper : UserControl
    {
        private const int HOTKEY_ID_ROBBERY = 9003;
        private const int HOTKEY_ID_RAID = 9004;
        private HwndSource _hwndSource;

        public TabMHelper()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            if (window == null) return;

            _hwndSource = HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
            if (_hwndSource != null) _hwndSource.AddHook(WndProc);

            RegisterHotkeys();
            StatusText.Text = "Готов к работе";
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            UnregisterHotkeys();
            if (_hwndSource != null)
            {
                _hwndSource.RemoveHook(WndProc);
                _hwndSource = null;
            }
        }

        private void RegisterHotkeys()
        {
            UnregisterHotkeys();
            var handle = GetHandle();
            if (handle != IntPtr.Zero)
            {
                int mod1, vk1;
                if (TryParseHotkey(TbHotkeyRobbery.Text, out mod1, out vk1))
                    RegisterHotKey(handle, HOTKEY_ID_ROBBERY, (uint)mod1, (uint)vk1);

                int mod2, vk2;
                if (TryParseHotkey(TbHotkeyRaid.Text, out mod2, out vk2))
                    RegisterHotKey(handle, HOTKEY_ID_RAID, (uint)mod2, (uint)vk2);
            }
        }

        private void UnregisterHotkeys()
        {
            var h = GetHandle();
            if (h != IntPtr.Zero)
            {
                UnregisterHotKey(h, HOTKEY_ID_ROBBERY);
                UnregisterHotKey(h, HOTKEY_ID_RAID);
            }
        }

        private IntPtr GetHandle()
        {
            var window = Window.GetWindow(this);
            return window == null ? IntPtr.Zero : new WindowInteropHelper(window).Handle;
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 0x0312) // WM_HOTKEY
            {
                int id = wParam.ToInt32();
                if (id == HOTKEY_ID_ROBBERY)
                {
                    StatusText.Text = "Нам1 — жми цифру (1-10)";
                    StatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
                    handled = true;
                }
                else if (id == HOTKEY_ID_RAID)
                {
                    StatusText.Text = "Нам2 — жми цифру (1-10)";
                    StatusText.Foreground = System.Windows.Media.Brushes.LightGreen;
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        private void HotkeyTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb == null) return;

            e.Handled = true;
            var mods = Keyboard.Modifiers;
            string text = ModifiersToString(mods);
            var key = (e.Key == Key.System) ? e.SystemKey : e.Key;

            if (key == Key.LeftShift || key == Key.RightShift ||
                key == Key.LeftCtrl || key == Key.RightCtrl ||
                key == Key.LeftAlt || key == Key.RightAlt ||
                key == Key.LWin || key == Key.RWin)
            {
                tb.Text = text.EndsWith("+") ? text.Substring(0, text.Length - 1) : text;
                RegisterHotkeys();
                return;
            }

            string keyString = KeyToDisplay(key);
            tb.Text = string.IsNullOrEmpty(text) ? keyString : (text + keyString);
            RegisterHotkeys();
        }

        private string ModifiersToString(ModifierKeys mods)
        {
            string s = "";
            if ((mods & ModifierKeys.Control) != 0) s += "Ctrl+";
            if ((mods & ModifierKeys.Alt) != 0) s += "Alt+";
            if ((mods & ModifierKeys.Shift) != 0) s += "Shift+";
            if ((mods & ModifierKeys.Windows) != 0) s += "Win+";
            return s;
        }

        private string KeyToDisplay(Key key)
        {
            if (key >= Key.D0 && key <= Key.D9) return ((int)key - (int)Key.D0).ToString();
            if (key >= Key.NumPad0 && key <= Key.NumPad9) return "Numpad" + ((int)key - (int)Key.NumPad0);
            return key.ToString();
        }

        private bool TryParseHotkey(string text, out int modifiers, out int vk)
        {
            modifiers = 0;
            vk = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            var parts = text.Split('+');
            string last = parts[parts.Length - 1].Trim();

            for (int i = 0; i < parts.Length - 1; i++)
            {
                string m = parts[i].Trim().ToLower();
                if (m == "ctrl") modifiers |= 0x0002;
                else if (m == "alt") modifiers |= 0x0001;
                else if (m == "shift") modifiers |= 0x0004;
                else if (m == "win") modifiers |= 0x0008;
            }

            if (last.StartsWith("Numpad") && last.Length == 6 && char.IsDigit(last[6]))
                vk = 0x60 + (last[6] - '0');
            else if (last.Length == 1 && char.IsDigit(last[0]))
                vk = 0x30 + (last[0] - '0');
            else
                vk = (int)KeyInterop.VirtualKeyFromKey((Key)Enum.Parse(typeof(Key), last, true));

            return vk != 0;
        }
    }
}