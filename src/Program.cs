using System;
using System.IO;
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

#if EDITION_FULL
                AppConfig firstConfig = ConfigStore.Load();
                Loc.SetLanguage(firstConfig.Language);
                if (!firstConfig.NoticeAccepted)
                {
                    string notice = Loc.T(
                        "欢迎使用 LI清。\n\n" +
                        "1. 本工具用于释放空闲内存；开启“清理时结束未排除程序”后，清理会结束未排除的普通程序，未保存的工作可能丢失，该功能默认关闭。\n" +
                        "2. 系统关键进程、安全软件与 LI清自身始终受到保护。\n" +
                        "3. 自动更新检查会访问发布源；设置页的下载量统计会读取公开的发布下载数据。\n" +
                        "4. 主题背景图片由你自行选择，保存在本机数据目录。\n\n" +
                        "点击“确定”即表示你已阅读并知晓以上内容。",
                        "Welcome to LI Qing.\n\n" +
                        "1. This tool releases idle memory. If \"Close non-excluded programs when cleaning\" is enabled, normal non-excluded programs will be closed and unsaved work may be lost; this option is off by default.\n" +
                        "2. Critical system processes, security software and LI Qing itself are always protected.\n" +
                        "3. Automatic update checks contact the release source; the download count on Settings reads public release statistics.\n" +
                        "4. Theme background images are chosen by you and kept in the local data folder.\n\n" +
                        "Click OK to confirm that you have read this notice.");
                    MessageBox.Show(notice, Loc.T("首次运行 · 用户须知", "First run · User notice"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    firstConfig.NoticeAccepted = true;
                    ConfigStore.Save(firstConfig);
                }
#endif
                try
                {
                    Application.Run(new MainForm(startMinimized, elevated, enableDeep, prepareDeep));
                }
                catch (Exception ex)
                {
                    try
                    {
                        File.AppendAllText(Path.Combine(ConfigStore.ConfigDirectory, "crash.log"),
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\n" + ex.ToString() + "\n\n");
                    }
                    catch { }
                    throw;
                }
                GC.KeepAlive(mutex);
            }
        }
    }
}
