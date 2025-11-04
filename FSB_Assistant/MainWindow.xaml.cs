using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Interop;
using WF = System.Windows.Forms;

using FSB_Assistant.Helpers;   // GlobalHotkeys
using FSB_Assistant.Views;     // OverlayWindow, TabZheton, TabPodskazki, TabMHelper

namespace FSB_Assistant
{
    public partial class MainWindow : Window
    {
        // ==== Трей ====
        private WF.NotifyIcon _trayIcon;

        // ==== Overlay & Hotkeys ====
        private HwndSource _source;
        private OverlayWindow _overlay;

        private const int HK_PROCESS = 2001;
        private const int HK_KOAP = 2002;
        private const int HK_UKRF = 2003;

        private const int WM_HOTKEY = 0x0312;

        public MainWindow()
        {
            InitializeComponent();

            // ===== Инициализация трея =====
            try
            {
                _trayIcon = new WF.NotifyIcon();
                string iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Assets\app.ico");
                if (System.IO.File.Exists(iconPath))
                    _trayIcon.Icon = new System.Drawing.Icon(iconPath);
                _trayIcon.Text = "FSB Assistant";
                _trayIcon.Visible = true;

                var trayMenu = new WF.ContextMenuStrip();
                trayMenu.Items.Add("Открыть", null, (s, e) =>
                {
                    this.Show();
                    this.WindowState = WindowState.Normal;
                    this.Activate();
                });
                trayMenu.Items.Add("Выход", null, (s, e) =>
                {
                    _trayIcon.Visible = false;
                    _trayIcon.Dispose();
                    Application.Current.Shutdown();
                });
                _trayIcon.ContextMenuStrip = trayMenu;

                _trayIcon.DoubleClick += (s, e) =>
                {
                    this.Show();
                    this.WindowState = WindowState.Normal;
                    this.Activate();
                };
            }
            catch { /* ignore */ }

            // ===== Overlay окно =====
            _overlay = new OverlayWindow();

            // Подписка на изменения хоткеев из вкладки "Подсказки"
            TabPodskazki.HotkeyChanged += (s, e) =>
            {
                RegisterOverlayHotkeys();
            };

            // Когда окно получило нативную ручку — подключаем хук и регистрируем хоткеи
            this.SourceInitialized += (s, e) =>
            {
                _source = (HwndSource)PresentationSource.FromVisual(this);
                if (_source != null)
                    _source.AddHook(WndProc);

                RegisterOverlayHotkeys();
            };

            // По умолчанию можно показать первую вкладку (если нужно)
            // SetActiveTab(BtnZheton, new Views.TabZheton(), animated: false);
        }

        // ================== Перетаскивание окна ==================
        private void DragWindow(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        // ================== Кнопки окна ==================
        private bool _wasHiddenToTray = false;
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            if (!_wasHiddenToTray && _trayIcon != null)
            {
                _trayIcon.BalloonTipTitle = "FSB Assistant";
                _trayIcon.BalloonTipText = "Приложение свернуто в трей и продолжает работать.";
                _trayIcon.ShowBalloonTip(3000);
                _wasHiddenToTray = true;
            }
        }
        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

        // ================== Навигация вкладок ==================
        private void BtnZheton_Click(object sender, RoutedEventArgs e) => SetActiveTab(BtnZheton, new Views.TabZheton());
        private void BtnPodskazki_Click(object sender, RoutedEventArgs e) => SetActiveTab(BtnPodskazki, new Views.TabPodskazki());
        private void BtnMHelper_Click(object sender, RoutedEventArgs e) => SetActiveTab(BtnMHelper, new Views.TabMHelper());

        private void SetActiveTab(Button active, UserControl content, bool animated = true)
        {
            // сброс стилей
            try
            {
                BtnZheton.Style = (Style)FindResource("TabButton");
                BtnPodskazki.Style = (Style)FindResource("TabButton");
                BtnMHelper.Style = (Style)FindResource("TabButton");
            }
            catch { /* если стиля нет - пропускаем */ }

            // активная
            try { active.Style = (Style)FindResource("ActiveTabButton"); } catch { }

            // контент + анимация появления
            if (animated && ContentCard != null)
            {
                var fadeOut = new DoubleAnimation(1, 0, new Duration(TimeSpan.FromMilliseconds(120)));
                fadeOut.Completed += (s, e) =>
                {
                    if (TabContent != null) TabContent.Content = content;
                    var fadeIn = new DoubleAnimation(0, 1, new Duration(TimeSpan.FromMilliseconds(160)))
                    { EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
                    ContentCard.BeginAnimation(OpacityProperty, fadeIn);
                };
                ContentCard.BeginAnimation(OpacityProperty, fadeOut);
            }
            else
            {
                if (TabContent != null) TabContent.Content = content;
            }
        }

        // ================== Регистрация хоткеев Overlay ==================
        private void RegisterOverlayHotkeys()
        {
            if (_source == null) return;
            var handle = _source.Handle;

            // снять прежние
            GlobalHotkeys.UnregisterAll(handle, HK_PROCESS, HK_KOAP, HK_UKRF);

            // зарегистрировать новые из Settings
            string hkProcess = Properties.Settings.Default.OverlayHotkey_Process ?? "F2";
            string hkKoap = Properties.Settings.Default.OverlayHotkey_Koap ?? "F3";
            string hkUkrf = Properties.Settings.Default.OverlayHotkey_Ukrf ?? "F4";

            GlobalHotkeys.Register(handle, HK_PROCESS, hkProcess);
            GlobalHotkeys.Register(handle, HK_KOAP, hkKoap);
            GlobalHotkeys.Register(handle, HK_UKRF, hkUkrf);
        }

        // ================== WndProc: ловим WM_HOTKEY ==================
        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                switch (id)
                {
                    case HK_PROCESS:
                        if (_overlay != null) _overlay.ToggleKind(OverlayWindow.OverlayKind.Process);
                        handled = true;
                        break;

                    case HK_KOAP:
                        if (_overlay != null) _overlay.ToggleKind(OverlayWindow.OverlayKind.Koap);
                        handled = true;
                        break;

                    case HK_UKRF:
                        if (_overlay != null) _overlay.ToggleKind(OverlayWindow.OverlayKind.Ukrf);
                        handled = true;
                        break;
                }
            }
            return IntPtr.Zero;
        }

        // ================== Очистка ==================
        protected override void OnClosed(EventArgs e)
        {
            try
            {
                if (_source != null)
                {
                    var h = _source.Handle;
                    GlobalHotkeys.UnregisterAll(h, HK_PROCESS, HK_KOAP, HK_UKRF);
                }
            }
            catch { }

            try
            {
                if (_overlay != null)
                {
                    _overlay.Close();
                    _overlay = null;
                }
            }
            catch { }

            try
            {
                if (_trayIcon != null)
                {
                    _trayIcon.Visible = false;
                    _trayIcon.Dispose();
                    _trayIcon = null;
                }
            }
            catch { }

            base.OnClosed(e);
        }
    }
}
