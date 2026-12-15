using System;
using System.Runtime.InteropServices;
using System.Text;

namespace TempWidgetV4.Services
{
    /// <summary>
    /// Ön planda tam ekran (Direct3D veya çerçevesiz tam ekran / Borderless Fullscreen)
    /// bir oyun ya da uygulama çalışıp çalışmadığını algılar.
    /// </summary>
    public static class FullscreenDetector
    {
        private const int QunsRunningD3dFullScreen = 3;
        private const uint MonitorDefaultToNearest = 2;
        private const int GwlStyle = -16;
        private const int WsCaption = 0x00C00000;

        public static bool IsFullscreenAppActive(IntPtr ownWindowHandle)
        {
            try
            {
                // 1. Sinyal: Windows'un kendi Direct3D tam ekran oyun bildirimi
                if (SHQueryUserNotificationState(out int state) == 0 && state == QunsRunningD3dFullScreen)
                    return true;

                // 2. Sinyal: Ön plan penceresinin monitörü görev çubuğu dahil tam kaplaması (Borderless Fullscreen)
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero || fg == ownWindowHandle)
                    return false;

                if (!IsWindowVisible(fg) || IsIconic(fg))
                    return false;

                string className = GetWindowClassName(fg);
                if (IsShellOrDesktopClass(className))
                    return false;

                if (!GetWindowRect(fg, out Rect winRect))
                    return false;

                IntPtr monitor = MonitorFromWindow(fg, MonitorDefaultToNearest);
                if (monitor == IntPtr.Zero)
                    return false;

                var monInfo = new MonitorInfo { cbSize = Marshal.SizeOf(typeof(MonitorInfo)) };
                if (!GetMonitorInfo(monitor, ref monInfo))
                    return false;

                Rect mon = monInfo.rcMonitor;
                Rect work = monInfo.rcWork;

                bool coversFullMonitor =
                    winRect.Left <= mon.Left + 2 &&
                    winRect.Top <= mon.Top + 2 &&
                    winRect.Right >= mon.Right - 2 &&
                    winRect.Bottom >= mon.Bottom - 2;

                if (!coversFullMonitor)
                    return false;

                // Görev çubuğu otomatik gizli sistemlerde (rcMonitor == rcWork) normal maksimize pencereleri
                // oyun sanmamak için pencerenin başlık çubuğu (WS_CAPTION) olup olmadığını kontrol et.
                bool taskbarHidden =
                    work.Left == mon.Left &&
                    work.Top == mon.Top &&
                    work.Right == mon.Right &&
                    work.Bottom == mon.Bottom;

                if (taskbarHidden)
                {
                    int style = GetWindowLong(fg, GwlStyle);
                    if ((style & WsCaption) == WsCaption)
                        return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsShellOrDesktopClass(string className)
        {
            return className.Equals("Progman", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("WorkerW", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("Shell_TrayWnd", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("Shell_SecondaryTrayWnd", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("NotifyIconOverflowWindow", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("Windows.UI.Core.CoreWindow", StringComparison.OrdinalIgnoreCase) ||
                   className.Equals("TaskListThumbnailWnd", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetWindowClassName(IntPtr hwnd)
        {
            var sb = new StringBuilder(128);
            int len = GetClassName(hwnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString() : string.Empty;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MonitorInfo
        {
            public int cbSize;
            public Rect rcMonitor;
            public Rect rcWork;
            public uint dwFlags;
        }

        [DllImport("shell32.dll")]
        private static extern int SHQueryUserNotificationState(out int pquns);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out Rect lpRect);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfo lpmi);

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    }
}
