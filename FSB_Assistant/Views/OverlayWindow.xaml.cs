using System;
using System.Windows;
using System.Windows.Media.Imaging;

namespace FSB_Assistant.Views
{
    public partial class OverlayWindow : Window
    {
        public enum OverlayKind { Process, Koap, Ukrf }

        private OverlayKind _current;

        public OverlayWindow()
        {
            InitializeComponent();
            Loaded += OverlayWindow_Loaded;
        }

        private void OverlayWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // позиция: левый верх, размер: половина экрана
            double sw = SystemParameters.PrimaryScreenWidth;
            double sh = SystemParameters.PrimaryScreenHeight;

            Width = sw * 0.75;
            Height = sh * 0.75;
            Left = 0;
            Top = 0;
        }

        public void ShowKind(OverlayKind kind)
        {
            _current = kind;
            string path = null;
            switch (kind)
            {
                case OverlayKind.Process:
                    path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Assets\Overlays\Process.png");
                    break;
                case OverlayKind.Koap:
                    path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Assets\Overlays\Koap.png");
                    break;
                case OverlayKind.Ukrf:
                    path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"Assets\Overlays\Ukrf.png");
                    break;
            }

            if (System.IO.File.Exists(path))
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.UriSource = new Uri(path, UriKind.Absolute);
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                Img.Source = bmp;
            }
            else
            {
                Img.Source = null;
            }

            if (this.Visibility != Visibility.Visible)
                this.Show();
        }

        public void ToggleKind(OverlayKind kind)
        {
            if (this.Visibility == Visibility.Visible && _current == kind)
            {
                this.Hide();
            }
            else
            {
                ShowKind(kind);
            }
        }
    }
}
