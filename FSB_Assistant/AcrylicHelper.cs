using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace FSB_Assistant
{
    public static class AcrylicHelper
    {
        private const int DWMWA_SYSTEMBACKDROP_TYPE = 38; // Win11 Backdrop
        private const int DWMSBT_MAINWINDOW = 2;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void ApplyAcrylic(Window window)
        {
            try
            {
                var hwnd = new WindowInteropHelper(window).Handle;

                int dark = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));

                int backdrop = DWMSBT_MAINWINDOW;
                DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int));
            }
            catch
            {
                // тихо игнорируем — на старых сборках просто не применится
            }
        }
    }
}
