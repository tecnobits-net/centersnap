using System;
using System.Threading;
using System.Windows.Forms;

namespace CenterSnap
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            uint showWindowMsg = NativeMethods.RegisterWindowMessage("CenterSnap_ShowWindow_Msg");

            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\CenterSnap_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    NativeMethods.PostMessage(NativeMethods.HWND_BROADCAST, showWindowMsg, IntPtr.Zero, IntPtr.Zero);
                    return;
                }

                try
                {
                    NativeMethods.SetProcessDpiAwarenessContext(NativeMethods.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
                }
                catch
                {
                    // Fallback gracefully on Windows versions earlier than Windows 10 1703.
                }

                bool startInTray = false;
                if (args != null)
                {
                    foreach (string arg in args)
                    {
                        if (string.Equals(arg, "--tray", StringComparison.OrdinalIgnoreCase))
                        {
                            startInTray = true;
                            break;
                        }
                    }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm(startInTray, showWindowMsg));
            }
        }
    }
}
