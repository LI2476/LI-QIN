using System;
using System.Threading;
using System.Windows.Forms;

namespace QingFengMem
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            bool startMinimized = false;
            bool elevated = false;
            bool enableDeep = false;
            bool prepareDeep = false;
            if (args != null)
            {
                for (int i = 0; i < args.Length; i++)
                {
                    if (string.Equals(args[i], "--minimized", StringComparison.OrdinalIgnoreCase)) startMinimized = true;
                    else if (string.Equals(args[i], "--elevated", StringComparison.OrdinalIgnoreCase)) elevated = true;
                    else if (string.Equals(args[i], "--enable-deep", StringComparison.OrdinalIgnoreCase)) enableDeep = true;
                    else if (string.Equals(args[i], "--prepare-deep", StringComparison.OrdinalIgnoreCase)) prepareDeep = true;
                }
            }

            // The elevated relaunch uses its own mutex so it can start before the old
            // standard-privilege instance finishes exiting.
            string mutexName = elevated
                ? "Local\\LIClear.Cleaner.Elevated"
                : "Local\\LIClear.Cleaner";

            bool createdNew;
            using (Mutex mutex = new Mutex(true, mutexName, out createdNew))
            {
                if (!createdNew)
                {
                    // An instance already exists. Bring it up unless this was a silent
                    // autostart attempt.
                    if (!startMinimized && !elevated)
                    {
                        try
                        {
                            IntPtr existing = Native.FindWindow(null, "LI清");
                            if (existing != IntPtr.Zero)
                            {
                                Native.ShowWindow(existing, Native.SwShow);
                                Native.PostMessage(existing, Native.WmAppOpen, IntPtr.Zero, IntPtr.Zero);
                            }
                        }
                        catch { }
                    }
                    return;
                }

                // The elevated instance uses a separate mutex so it can take over during
                // a relaunch. A normal launch (including --minimized autostart) should still
                // notice that elevated window and avoid opening a duplicate UI.
                if (!elevated && !startMinimized)
                {
                    try
                    {
                        IntPtr existing = Native.FindWindow(null, "LI清");
                        if (existing != IntPtr.Zero)
                        {
                            Native.ShowWindow(existing, Native.SwShow);
                            Native.PostMessage(existing, Native.WmAppOpen, IntPtr.Zero, IntPtr.Zero);
                            return;
                        }
                    }
                    catch { }
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
                {
                    try
                    {
                        MessageBox.Show(
                            Loc.T("程序遇到意外错误：\n", "An unexpected error occurred:\n") + e.Exception.Message + "\n\n" + Loc.T("请重新打开程序后重试。", "Please reopen the program and try again."),
                            "LI清", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch { }
                };

                Application.Run(new MainForm(startMinimized, elevated, enableDeep, prepareDeep));
                GC.KeepAlive(mutex);
            }
        }
    }
}
