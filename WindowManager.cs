using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace CenterSnap
{
    internal sealed class WindowInfo
    {
        public IntPtr Handle { get; set; }
        public string Title { get; set; }
        public string ClassName { get; set; }
        public Bitmap IconBitmap { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int MonitorIndex { get; set; }
        public bool IsPrimaryMonitor { get; set; }
        public bool IsMinimized { get; set; }
        public bool IsMaximized { get; set; }
        public bool IsResizable { get; set; }

        public string SizeStatusText
        {
            get
            {
                string monitorRole = IsPrimaryMonitor ? "Primary" : "Secondary";
                return string.Format("Current size: {0} \u00D7 {1} px \u2022 Monitor {2} ({3})",
                    Width, Height, MonitorIndex, monitorRole);
            }
        }
    }

    internal static class WindowManager
    {
        private static readonly HashSet<string> ExcludedClassNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Progman",
            "WorkerW",
            "Shell_TrayWnd",
            "Shell_SecondaryTrayWnd",
            "DV2ControlHost",
            "Windows.UI.Core.CoreWindow",
            "EdgeUiInputTopWndClass",
            "EdgeUiInputWndClass",
            "LockScreenBackstopFrame",
            "ForegroundStaging"
        };

        internal static List<WindowInfo> GetOpenWindows(IntPtr selfHandle)
        {
            var results = new List<WindowInfo>();
            uint selfPid = (uint)Process.GetCurrentProcess().Id;

            NativeMethods.EnumWindows((hWnd, lParam) =>
            {
                if (!IsEligibleWindow(hWnd, selfHandle, selfPid))
                    return true;

                WindowInfo info = InspectWindow(hWnd, includeIcon: true);
                if (info != null)
                    results.Add(info);

                return true;
            }, IntPtr.Zero);

            return results;
        }

        internal static bool IsEligibleWindow(IntPtr hWnd, IntPtr selfHandle, uint selfPid)
        {
            if (hWnd == IntPtr.Zero || hWnd == selfHandle)
                return false;

            if (!NativeMethods.IsWindow(hWnd) || !NativeMethods.IsWindowVisible(hWnd))
                return false;

            uint pid;
            NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
            if (pid == selfPid)
                return false;

            int cloaked = 0;
            if (NativeMethods.DwmGetWindowAttribute(hWnd, NativeMethods.DWMWA_CLOAKED, out cloaked, sizeof(int)) == 0 && cloaked != 0)
                return false;

            uint style = unchecked((uint)NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_STYLE).ToInt64());
            if ((style & NativeMethods.WS_CHILD) != 0)
                return false;

            uint exStyle = unchecked((uint)NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_EXSTYLE).ToInt64());
            bool isToolWindow = (exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0;
            bool isAppWindow = (exStyle & NativeMethods.WS_EX_APPWINDOW) != 0;
            if (isToolWindow && !isAppWindow)
                return false;

            int textLen = NativeMethods.GetWindowTextLength(hWnd);
            if (textLen <= 0)
                return false;

            string className = GetClassName(hWnd);
            if (ExcludedClassNames.Contains(className))
                return false;

            string title = GetWindowTitle(hWnd);
            if (string.IsNullOrWhiteSpace(title))
                return false;

            if (!NativeMethods.IsIconic(hWnd))
            {
                NativeMethods.RECT rect;
                if (!NativeMethods.GetWindowRect(hWnd, out rect) || rect.Width <= 0 || rect.Height <= 0)
                    return false;
            }

            return true;
        }

        internal static WindowInfo InspectWindow(IntPtr hWnd, bool includeIcon)
        {
            if (hWnd == IntPtr.Zero || !NativeMethods.IsWindow(hWnd))
                return null;

            string title = GetWindowTitle(hWnd);
            string className = GetClassName(hWnd);
            bool isMinimized = NativeMethods.IsIconic(hWnd);
            bool isMaximized = NativeMethods.IsZoomed(hWnd);

            uint style = unchecked((uint)NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_STYLE).ToInt64());
            bool isResizable = (style & NativeMethods.WS_THICKFRAME) != 0;

            NativeMethods.RECT visibleBounds = GetVisibleWindowRect(hWnd);
            Screen screen = Screen.FromHandle(hWnd);
            int monitorIndex = GetMonitorIndex(screen);

            return new WindowInfo
            {
                Handle = hWnd,
                Title = title,
                ClassName = className,
                IconBitmap = includeIcon ? ExtractWindowIconBitmap(hWnd, 16) : null,
                Width = Math.Max(0, visibleBounds.Width),
                Height = Math.Max(0, visibleBounds.Height),
                MonitorIndex = monitorIndex,
                IsPrimaryMonitor = screen.Primary,
                IsMinimized = isMinimized,
                IsMaximized = isMaximized,
                IsResizable = isResizable
            };
        }

        internal static bool CenterWindow(IntPtr hWnd, ResizePreset preset)
        {
            if (hWnd == IntPtr.Zero || !NativeMethods.IsWindow(hWnd))
                return false;

            if (NativeMethods.IsIconic(hWnd) || NativeMethods.IsZoomed(hWnd))
            {
                NativeMethods.ShowWindow(hWnd, NativeMethods.SW_RESTORE);
            }

            NativeMethods.RECT winRect;
            if (!NativeMethods.GetWindowRect(hWnd, out winRect))
                return false;

            NativeMethods.RECT frameRect;
            bool hasDwm = NativeMethods.DwmGetWindowAttribute(
                hWnd,
                NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS,
                out frameRect,
                Marshal.SizeOf(typeof(NativeMethods.RECT))) == 0;

            if (!hasDwm || frameRect.Width <= 0 || frameRect.Height <= 0)
            {
                frameRect = winRect;
            }

            int insetLeft = frameRect.Left - winRect.Left;
            int insetTop = frameRect.Top - winRect.Top;
            int insetRight = winRect.Right - frameRect.Right;
            int insetBottom = winRect.Bottom - frameRect.Bottom;

            // Sanity clamp in case of unusual non-standard window metrics.
            if (insetLeft < -32 || insetLeft > 64) insetLeft = 0;
            if (insetTop < -32 || insetTop > 64) insetTop = 0;
            if (insetRight < -32 || insetRight > 64) insetRight = 0;
            if (insetBottom < -32 || insetBottom > 64) insetBottom = 0;

            Screen screen = Screen.FromHandle(hWnd);
            Rectangle workArea = screen.WorkingArea;

            uint style = unchecked((uint)NativeMethods.GetWindowLongPtr(hWnd, NativeMethods.GWL_STYLE).ToInt64());
            bool isResizable = (style & NativeMethods.WS_THICKFRAME) != 0;
            bool shouldResize = preset != ResizePreset.KeepOriginal && isResizable;

            int targetVisibleWidth = frameRect.Width;
            int targetVisibleHeight = frameRect.Height;

            if (shouldResize)
            {
                switch (preset)
                {
                    case ResizePreset.Preset720p:
                        targetVisibleWidth = 1280;
                        targetVisibleHeight = 720;
                        break;
                    case ResizePreset.Preset900p:
                        targetVisibleWidth = 1600;
                        targetVisibleHeight = 900;
                        break;
                    case ResizePreset.Preset80Percent:
                        targetVisibleWidth = (int)Math.Round(workArea.Width * 0.80);
                        targetVisibleHeight = (int)Math.Round(workArea.Height * 0.80);
                        break;
                }

                // Clamp to monitor WorkingArea so the window never overflows smaller displays.
                targetVisibleWidth = Math.Min(targetVisibleWidth, workArea.Width);
                targetVisibleHeight = Math.Min(targetVisibleHeight, workArea.Height);
            }

            int targetVisibleLeft = workArea.Left + (workArea.Width - targetVisibleWidth) / 2;
            int targetVisibleTop = workArea.Top + (workArea.Height - targetVisibleHeight) / 2;

            int posX = targetVisibleLeft - insetLeft;
            int posY = targetVisibleTop - insetTop;
            int posW = targetVisibleWidth + insetLeft + insetRight;
            int posH = targetVisibleHeight + insetTop + insetBottom;

            uint flags = NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE;
            if (!shouldResize)
            {
                flags |= NativeMethods.SWP_NOSIZE;
            }

            bool moved = NativeMethods.SetWindowPos(hWnd, IntPtr.Zero, posX, posY, posW, posH, flags);
            if (!moved)
                return false;

            // If the target app enforced a minimum/maximum size constraint, re-center with its actual size.
            if (shouldResize)
            {
                NativeMethods.RECT actualVisible = GetVisibleWindowRect(hWnd);
                if (actualVisible.Width > 0 && actualVisible.Height > 0 &&
                    (actualVisible.Width != targetVisibleWidth || actualVisible.Height != targetVisibleHeight))
                {
                    NativeMethods.RECT actualWin;
                    if (NativeMethods.GetWindowRect(hWnd, out actualWin))
                    {
                        int actualInsetLeft = actualVisible.Left - actualWin.Left;
                        int actualInsetTop = actualVisible.Top - actualWin.Top;
                        int adjustedX = workArea.Left + (workArea.Width - actualVisible.Width) / 2 - actualInsetLeft;
                        int adjustedY = workArea.Top + (workArea.Height - actualVisible.Height) / 2 - actualInsetTop;
                        NativeMethods.SetWindowPos(
                            hWnd,
                            IntPtr.Zero,
                            adjustedX,
                            adjustedY,
                            0,
                            0,
                            NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOZORDER | NativeMethods.SWP_NOACTIVATE);
                    }
                }
            }

            return true;
        }

        private static NativeMethods.RECT GetVisibleWindowRect(IntPtr hWnd)
        {
            NativeMethods.RECT frameRect;
            if (NativeMethods.DwmGetWindowAttribute(
                hWnd,
                NativeMethods.DWMWA_EXTENDED_FRAME_BOUNDS,
                out frameRect,
                Marshal.SizeOf(typeof(NativeMethods.RECT))) == 0 &&
                frameRect.Width > 0 && frameRect.Height > 0)
            {
                return frameRect;
            }

            NativeMethods.RECT winRect;
            NativeMethods.GetWindowRect(hWnd, out winRect);
            return winRect;
        }

        private static int GetMonitorIndex(Screen targetScreen)
        {
            Screen[] allScreens = Screen.AllScreens;
            for (int i = 0; i < allScreens.Length; i++)
            {
                if (string.Equals(allScreens[i].DeviceName, targetScreen.DeviceName, StringComparison.OrdinalIgnoreCase))
                    return i + 1;
            }
            return 1;
        }

        private static string GetWindowTitle(IntPtr hWnd)
        {
            int length = NativeMethods.GetWindowTextLength(hWnd);
            if (length <= 0) return string.Empty;
            var sb = new StringBuilder(length + 1);
            NativeMethods.GetWindowText(hWnd, sb, sb.Capacity);
            return sb.ToString().Trim();
        }

        private static string GetClassName(IntPtr hWnd)
        {
            var sb = new StringBuilder(256);
            NativeMethods.GetClassName(hWnd, sb, sb.Capacity);
            return sb.ToString();
        }

        private static Bitmap ExtractWindowIconBitmap(IntPtr hWnd, int size)
        {
            IntPtr hIcon = GetWindowIconHandle(hWnd);
            if (hIcon != IntPtr.Zero)
            {
                try
                {
                    using (Icon icon = Icon.FromHandle(hIcon))
                    using (Icon sized = new Icon(icon, size, size))
                    {
                        return sized.ToBitmap();
                    }
                }
                catch
                {
                    // Fall through to executable icon extraction.
                }
            }

            string exePath = GetProcessExecutablePath(hWnd);
            if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
            {
                try
                {
                    using (Icon assoc = Icon.ExtractAssociatedIcon(exePath))
                    {
                        if (assoc != null)
                        {
                            using (Icon sized = new Icon(assoc, size, size))
                            {
                                return sized.ToBitmap();
                            }
                        }
                    }
                }
                catch
                {
                    // Fall back to default app icon bitmap.
                }
            }

            return CreateFallbackWindowIcon(size);
        }

        private static IntPtr GetWindowIconHandle(IntPtr hWnd)
        {
            IntPtr hIcon = IntPtr.Zero;

            if (NativeMethods.SendMessageTimeout(
                hWnd,
                NativeMethods.WM_GETICON,
                new IntPtr(NativeMethods.ICON_SMALL2),
                IntPtr.Zero,
                NativeMethods.SMTO_ABORTIFHUNG,
                80,
                out hIcon) != IntPtr.Zero && hIcon != IntPtr.Zero)
            {
                return hIcon;
            }

            if (NativeMethods.SendMessageTimeout(
                hWnd,
                NativeMethods.WM_GETICON,
                new IntPtr(NativeMethods.ICON_SMALL),
                IntPtr.Zero,
                NativeMethods.SMTO_ABORTIFHUNG,
                80,
                out hIcon) != IntPtr.Zero && hIcon != IntPtr.Zero)
            {
                return hIcon;
            }

            if (NativeMethods.SendMessageTimeout(
                hWnd,
                NativeMethods.WM_GETICON,
                new IntPtr(NativeMethods.ICON_BIG),
                IntPtr.Zero,
                NativeMethods.SMTO_ABORTIFHUNG,
                80,
                out hIcon) != IntPtr.Zero && hIcon != IntPtr.Zero)
            {
                return hIcon;
            }

            hIcon = NativeMethods.GetClassLongPtr(hWnd, NativeMethods.GCLP_HICONSM);
            if (hIcon != IntPtr.Zero) return hIcon;

            return NativeMethods.GetClassLongPtr(hWnd, NativeMethods.GCLP_HICON);
        }

        private static string GetProcessExecutablePath(IntPtr hWnd)
        {
            uint pid;
            NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
            if (pid == 0) return null;

            IntPtr hProcess = NativeMethods.OpenProcess(NativeMethods.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
            if (hProcess == IntPtr.Zero) return null;

            try
            {
                var sb = new StringBuilder(1024);
                int capacity = sb.Capacity;
                if (NativeMethods.QueryFullProcessImageName(hProcess, 0, sb, ref capacity))
                    return sb.ToString();
                return null;
            }
            finally
            {
                NativeMethods.CloseHandle(hProcess);
            }
        }

        private static Bitmap CreateFallbackWindowIcon(int size)
        {
            var bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var bg = new SolidBrush(Color.FromArgb(62, 62, 66)))
                using (var border = new Pen(Color.FromArgb(130, 130, 135), 1f))
                using (var bar = new SolidBrush(Color.FromArgb(0, 120, 212)))
                {
                    g.FillRectangle(bg, 1, 2, size - 3, size - 4);
                    g.FillRectangle(bar, 1, 2, size - 3, 4);
                    g.DrawRectangle(border, 1, 2, size - 3, size - 4);
                }
            }
            return bmp;
        }
    }
}
