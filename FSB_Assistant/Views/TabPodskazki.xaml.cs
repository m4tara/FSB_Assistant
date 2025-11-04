using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace FSB_Assistant.Views
{
    public partial class TabPodskazki : UserControl
    {
        // событие для MainWindow — сообщаем, что хоткеи поменялись
        public static event EventHandler HotkeyChanged;

        private TextBox _currentHotkeyBox = null;
        private string _previousValue = "";

        public TabPodskazki()
        {
            InitializeComponent();

            // загружаем значения из Settings (или дефолты)
            TbHotProcess.Text = string.IsNullOrWhiteSpace(Properties.Settings.Default.OverlayHotkey_Process)
                ? "F2" : Properties.Settings.Default.OverlayHotkey_Process;

            TbHotKoap.Text = string.IsNullOrWhiteSpace(Properties.Settings.Default.OverlayHotkey_Koap)
                ? "F3" : Properties.Settings.Default.OverlayHotkey_Koap;

            TbHotUkrf.Text = string.IsNullOrWhiteSpace(Properties.Settings.Default.OverlayHotkey_Ukrf)
                ? "F4" : Properties.Settings.Default.OverlayHotkey_Ukrf;

            // подписки
            TbHotProcess.PreviewMouseLeftButtonDown += HotkeyField_Click;
            TbHotKoap.PreviewMouseLeftButtonDown += HotkeyField_Click;
            TbHotUkrf.PreviewMouseLeftButtonDown += HotkeyField_Click;

            this.AddHandler(Border.MouseLeftButtonDownEvent,
                new MouseButtonEventHandler(Border_Click), true);

            this.AddHandler(Keyboard.PreviewKeyDownEvent,
                new KeyEventHandler(TabPodskazki_PreviewKeyDown), true);
        }

        private void HotkeyField_Click(object sender, MouseButtonEventArgs e)
        {
            BeginCapture(sender as TextBox);
            e.Handled = true;
        }

        private void Border_Click(object sender, MouseButtonEventArgs e)
        {
            DependencyObject dep = e.OriginalSource as DependencyObject;
            TextBox tb = FindAncestor<TextBox>(dep);
            if (tb == null) tb = FindDescendant<TextBox>(dep);

            if (tb == TbHotProcess || tb == TbHotKoap || tb == TbHotUkrf)
            {
                BeginCapture(tb);
                e.Handled = true;
            }
        }

        private void BeginCapture(TextBox tb)
        {
            if (tb == null || _currentHotkeyBox != null)
                return;

            _currentHotkeyBox = tb;
            _previousValue = _currentHotkeyBox.Text;
            _currentHotkeyBox.Text = "";

            // мягкая подсветка при вводе
            _currentHotkeyBox.BorderThickness = new Thickness(2);
            _currentHotkeyBox.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4DA3FF"));

            _currentHotkeyBox.Focus();
        }

        private void TabPodskazki_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (_currentHotkeyBox == null)
                return;

            // Esc — отменяем
            if (e.Key == Key.Escape)
            {
                _currentHotkeyBox.Text = _previousValue;
                ExitHotkeyMode();
                e.Handled = true;
                return;
            }

            // чистые модификаторы — ждём основную клавишу
            if (IsPureModifier(e.Key))
            {
                e.Handled = true;
                return;
            }

            string result = "";
            ModifierKeys mods = Keyboard.Modifiers;

            if ((mods & ModifierKeys.Control) != 0) result += "Ctrl+";
            if ((mods & ModifierKeys.Alt) != 0) result += "Alt+";
            if ((mods & ModifierKeys.Shift) != 0) result += "Shift+";

            // Alt-комбинации → SystemKey
            Key mainKey = (e.Key == Key.System) ? e.SystemKey : e.Key;

            string keyStr = KeyToDisplay(mainKey);
            if (string.IsNullOrEmpty(keyStr))
            {
                e.Handled = true;
                return;
            }

            _currentHotkeyBox.Text = result + keyStr;
            ExitHotkeyMode();
            e.Handled = true;
        }

        private void ExitHotkeyMode()
        {
            if (_currentHotkeyBox != null)
            {
                _currentHotkeyBox.BorderThickness = new Thickness(0);
                _currentHotkeyBox.BorderBrush = Brushes.Transparent;
                _currentHotkeyBox = null;
            }
        }

        private static bool IsPureModifier(Key k)
        {
            return k == Key.LeftCtrl || k == Key.RightCtrl ||
                   k == Key.LeftAlt || k == Key.RightAlt ||
                   k == Key.LeftShift || k == Key.RightShift ||
                   k == Key.LWin || k == Key.RWin ||
                   k == Key.System;
        }

        private static string KeyToDisplay(Key key)
        {
            // цифры 0..9
            if (key >= Key.D0 && key <= Key.D9) return ((int)key - (int)Key.D0).ToString();
            // Num0..Num9
            if (key >= Key.NumPad0 && key <= Key.NumPad9) return "Num" + ((int)key - (int)Key.NumPad0);
            // F1..F24
            if (key >= Key.F1 && key <= Key.F24) return "F" + ((int)key - (int)Key.F1 + 1);
            // A..Z
            if (key >= Key.A && key <= Key.Z) return key.ToString().ToUpperInvariant();

            switch (key)
            {
                case Key.Tab: return "Tab";
                case Key.Space: return "Space";
                case Key.Return: return "Enter";
                case Key.Back: return "Backspace";
                case Key.Delete: return "Delete";
                case Key.Insert: return "Insert";
                case Key.Home: return "Home";
                case Key.End: return "End";
                case Key.PageUp: return "PageUp";
                case Key.PageDown: return "PageDown";
                case Key.Up: return "Up";
                case Key.Down: return "Down";
                case Key.Left: return "Left";
                case Key.Right: return "Right";
                case Key.OemPlus: return "+";
                case Key.OemMinus: return "-";
                case Key.OemComma: return ",";
                case Key.OemPeriod: return ".";
                case Key.Oem1: return ";";
                case Key.Oem2: return "/";
                case Key.Oem3: return "`";
                case Key.Oem4: return "[";
                case Key.Oem5: return "\\";
                case Key.Oem6: return "]";
                case Key.Oem7: return "'";
                default: return key.ToString();
            }
        }

        private static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            while (current != null)
            {
                T t = current as T;
                if (t != null) return t;
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        private static T FindDescendant<T>(DependencyObject current) where T : DependencyObject
        {
            if (current == null) return null;
            int count = VisualTreeHelper.GetChildrenCount(current);
            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(current, i);
                T t = child as T;
                if (t != null) return t;
                T deeper = FindDescendant<T>(child);
                if (deeper != null) return deeper;
            }
            return null;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // сохраняем хоткеи
            Properties.Settings.Default.OverlayHotkey_Process = string.IsNullOrWhiteSpace(TbHotProcess.Text) ? "F2" : TbHotProcess.Text;
            Properties.Settings.Default.OverlayHotkey_Koap = string.IsNullOrWhiteSpace(TbHotKoap.Text) ? "F3" : TbHotKoap.Text;
            Properties.Settings.Default.OverlayHotkey_Ukrf = string.IsNullOrWhiteSpace(TbHotUkrf.Text) ? "F4" : TbHotUkrf.Text;
            Properties.Settings.Default.Save();

            // уведомляем главное окно
            EventHandler handler = HotkeyChanged;
            if (handler != null) handler(this, EventArgs.Empty);

            MessageBox.Show("Сохранено. Горячие клавиши обновлены.", "Подсказки");
        }
    }
}
