using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QingFengMem
{
    internal sealed class HitTarget
    {
        public string Id;
        public RectangleF Bounds;
        public HitTarget(string id, float x, float y, float w, float h)
        {
            Id = id;
            Bounds = new RectangleF(x, y, w, h);
        }
        public HitTarget(string id, RectangleF bounds)
        {
            Id = id;
            Bounds = bounds;
        }
    }

    internal sealed partial class MainForm : Form
    {
        // Layout constants shared by painting and hit testing (logical pixels at 96 DPI).
        private const int ExVisibleRows = 6;
        private const int ExRowHeight = 46;
        private const int ExListTop = 252;
        private const int SugVisibleRows = 8;
        private const int SugListTop = 198;
        private const int SugRowHeight = 40;

        private readonly float scale;
        private AppConfig config;
        private readonly bool startMinimized;
        private readonly bool elevationAttempted;
        private readonly bool pendingEnableDeep;
        private readonly bool pendingPrepareDeep;
        private readonly bool isAdmin;
        private readonly string selfName;
        private readonly Icon appIcon;

        private int page = 0;
        private string hoverId = "";
        private string pressedId = "";
        private Timer tickTimer;
        private Timer toastTimer;
        private NotifyIcon tray;
        private ContextMenuStrip trayMenu;
        private ToolStripMenuItem trayAutoItem;
        private bool allowExit = false;
        private bool exitingForElevation = false;
        private string deepPolicyMessage = "";
        private bool deepPolicyError = false;
        private bool cleaning = false;
        private bool firstHideHintShown = false;
        private bool startupEnabled = false;
        private Size appliedRegionSize = Size.Empty;

        private DateTime nextAutoLocal = DateTime.MinValue;
        private int tickCount = 0;
        private ulong totalBytes = 0;
        private ulong availBytes = 0;
        private bool memoryAvailable = false;

        private IntPtr lastForegroundHwnd = IntPtr.Zero;
        private string foregroundName = "";
        private readonly Dictionary<string, DateTime> recentActive = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        private DateTime lastPrune = DateTime.MinValue;

        private string toastMessage = "";
        private bool toastError = false;

        private TextBox exInput;
        private List<RunningProcessInfo> runningProcesses = new List<RunningProcessInfo>();
        private List<RunningRow> displayRows = new List<RunningRow>();
        private int runMode = 0;
        private readonly HashSet<string> expandedGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private int exScroll = 0;
        private int sugScroll = 0;
        private readonly Dictionary<string, Icon> appIcons = new Dictionary<string, Icon>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> appIconPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> appIconsMissing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public MainForm(bool startMinimizedArg, bool elevationAttemptedArg, bool enableDeepArg, bool prepareDeepArg)
        {
            startMinimized = startMinimizedArg;
            elevationAttempted = elevationAttemptedArg;
            pendingEnableDeep = enableDeepArg;
            pendingPrepareDeep = prepareDeepArg;
            config = ConfigStore.Load();
            isAdmin = Cleaner.IsAdministrator();
            selfName = SafeSelfName();

            using (Graphics screen = Graphics.FromHwnd(IntPtr.Zero))
            {
                scale = screen.DpiX / 96f;
            }
            if (scale < 0.75f) scale = 0.75f;
            if (scale > 3.5f) scale = 3.5f;

            try
            {
                appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch { appIcon = null; }
            if (appIcon == null) appIcon = SystemIcons.Application;

            Text = "LI清";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size((int)Math.Round(UiTheme.W * scale), (int)Math.Round(UiTheme.H * scale));
            BackColor = UiTheme.Background;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Icon = appIcon;
            AutoScaleMode = AutoScaleMode.None;
            Font = UiTheme.Font(9f, FontStyle.Regular);

            if (startMinimized)
            {
                ShowInTaskbar = false;
                WindowState = FormWindowState.Minimized;
            }

            StartupManager.RefreshPathIfEnabled();
            startupEnabled = StartupManager.IsEnabled();

            BuildTray();
            BuildInput();
            BuildTimers();
            SetupEvents();

            if (!Native.TryGetPhysicalMemory(out totalBytes, out availBytes))
            {
                memoryAvailable = false;
            }
            else memoryAvailable = true;

            nextAutoLocal = DateTime.Now.AddMinutes(config.IntervalMinutes);
#if AUTOTEST
            nextAutoLocal = DateTime.Now.AddSeconds(3);
#endif
        }

        private static string SafeSelfName()
        {
            try { return Process.GetCurrentProcess().ProcessName; }
            catch { return "LIClear"; }
        }

        private void BuildInput()
        {
            exInput = new TextBox();
            exInput.BorderStyle = BorderStyle.None;
            exInput.BackColor = UiTheme.InputBg;
            exInput.ForeColor = UiTheme.Ink;
            exInput.Font = UiTheme.Font(10f, FontStyle.Regular);
            exInput.MaxLength = 100;
            exInput.AutoSize = false;
            exInput.Visible = false;
            exInput.TabStop = true;
            Controls.Add(exInput);
            exInput.KeyDown += ExInputKeyDown;
            exInput.HandleCreated += delegate { ApplyCueBanner(); };
            exInput.Enter += delegate { Invalidate(); };
            exInput.Leave += delegate { Invalidate(); };
            PositionInput();
        }

        private void PositionInput()
        {
            if (exInput == null) return;
            int fieldH = (int)Math.Round(40f * scale);
            int tbH = (int)Math.Round(26f * scale);
            exInput.SetBounds(
                (int)Math.Round(260f * scale),
                (int)Math.Round(172f * scale) + (fieldH - tbH) / 2,
                (int)Math.Round(234f * scale),
                tbH);
        }

        private void ApplyCueBanner()
        {
            try
            {
                if (exInput != null && exInput.IsHandleCreated)
                    Native.SendMessageCue(exInput.Handle, 0x1501, new IntPtr(1), "输入程序名，如 chrome");
            }
            catch { }
        }

        private void BuildTimers()
        {
            tickTimer = new Timer();
            tickTimer.Interval = 1000;
            tickTimer.Tick += TickTimerTick;
            tickTimer.Start();

            toastTimer = new Timer();
            toastTimer.Interval = 2800;
            toastTimer.Tick += delegate
            {
                toastTimer.Stop();
                toastMessage = "";
                Invalidate();
            };
        }

        private void BuildTray()
        {
            trayMenu = new ContextMenuStrip();
            ToolStripMenuItem openItem = new ToolStripMenuItem("打开主界面");
            openItem.Font = new Font(openItem.Font, FontStyle.Bold);
            openItem.Click += delegate { ShowFromTray(); };
            ToolStripMenuItem cleanItem = new ToolStripMenuItem("立即清理");
            cleanItem.Click += delegate { StartClean(false); };
            trayAutoItem = new ToolStripMenuItem("自动清理");
            trayAutoItem.CheckOnClick = false;
            trayAutoItem.Click += delegate { SetAutoClean(!config.AutoClean, true); };
            ToolStripMenuItem exitItem = new ToolStripMenuItem("退出");
            exitItem.Click += delegate { ExitApplication(); };
            trayMenu.Items.Add(openItem);
            trayMenu.Items.Add(cleanItem);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(trayAutoItem);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(exitItem);

            tray = new NotifyIcon();
            tray.Icon = appIcon;
            tray.Text = "LI清";
            tray.ContextMenuStrip = trayMenu;
            tray.Visible = true;
            tray.DoubleClick += delegate { ShowFromTray(); };
            UpdateTrayState();
        }

        private void UpdateTrayState()
        {
            if (tray == null) return;
            string text = config.AutoClean
                ? "LI清 · 每" + config.IntervalMinutes + "分钟自动清理"
                : "LI清 · 自动清理已关闭";
            if (text.Length > 60) text = text.Substring(0, 60);
            tray.Text = text;
            if (trayAutoItem != null) trayAutoItem.Checked = config.AutoClean;
        }

        private void SetupEvents()
        {
            Shown += MainFormShown;
            FormClosing += MainFormClosing;
            FormClosed += delegate
            {
                if (tickTimer != null) tickTimer.Stop();
                if (toastTimer != null) toastTimer.Stop();
                DisposeTray();
                foreach (Icon icon in appIcons.Values)
                {
                    try { if (icon != null) icon.Dispose(); } catch { }
                }
                appIcons.Clear();
            };
            MouseMove += MainFormMouseMove;
            MouseDown += MainFormMouseDown;
            MouseUp += MainFormMouseUp;
            MouseLeave += delegate
            {
                if (hoverId.Length > 0 && pressedId.Length == 0)
                {
                    hoverId = "";
                    Cursor = Cursors.Default;
                    Invalidate();
                }
            };
            MouseWheel += MainFormMouseWheel;
            Resize += delegate
            {
                if (WindowState == FormWindowState.Minimized && Visible)
                {
                    // If the user minimizes through the taskbar or Win+Down, behave like the tray button.
                    if (!startMinimized || IsHandleCreated)
                    {
                        BeginInvoke(new Action(delegate
                        {
                            if (Visible && WindowState == FormWindowState.Minimized) HideToTray(false);
                        }));
                    }
                }
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            appliedRegionSize = Size.Empty;
            ApplyRoundedRegion();
            ApplyCueBanner();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState != FormWindowState.Minimized && IsHandleCreated)
                ApplyRoundedRegion();
        }

        private void ApplyRoundedRegion()
        {
            try
            {
                if (!IsHandleCreated) return;
                if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
                if (appliedRegionSize == ClientSize) return;
                using (GraphicsPath path = UiTheme.RoundRect(new RectangleF(0, 0, ClientSize.Width, ClientSize.Height), 18f * scale))
                {
                    Region old = Region;
                    Region = new Region(path);
                    appliedRegionSize = ClientSize;
                    if (old != null) old.Dispose();
                }
            }
            catch { }
        }

        private void MainFormShown(object sender, EventArgs e)
        {
            RefreshMemory();
            UpdateForeground();
            InitializeDeepCleanPolicy();
            if (exitingForElevation) return;

            if (startMinimized)
            {
                HideToTray(false);
                if (deepPolicyMessage.Length > 0 && tray != null)
                {
                    try
                    {
                        tray.ShowBalloonTip(3800, "LI清", deepPolicyMessage,
                            deepPolicyError ? ToolTipIcon.Warning : ToolTipIcon.None);
                    }
                    catch { }
                }
            }
            else
            {
                Activate();
                UpdateForeground();
                if (deepPolicyMessage.Length > 0) ShowToast(deepPolicyMessage, deepPolicyError);
            }
            Invalidate();
        }

        private void MainFormClosing(object sender, FormClosingEventArgs e)
        {
            if (!allowExit && config.MinimizeToTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray(true);
            }
            else
            {
                DisposeTray();
            }
        }

        private void DisposeTray()
        {
            try
            {
                if (tray != null)
                {
                    tray.Visible = false;
                    tray.Dispose();
                    tray = null;
                }
            }
            catch { }
        }

        private void HideToTray(bool showHint)
        {
            Hide();
            if (showHint && !firstHideHintShown && tray != null)
            {
                firstHideHintShown = true;
                try
                {
                    tray.ShowBalloonTip(3200, "LI清",
                        "已最小化到托盘，将在后台继续自动清理内存。右键托盘图标可退出。", ToolTipIcon.None);
                }
                catch { }
            }
        }

        private void ShowFromTray()
        {
            if (!Visible)
            {
                if (!ShowInTaskbar)
                {
                    ShowInTaskbar = true;
                    WindowState = FormWindowState.Normal;
                }
                Show();
            }
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            Activate();
            BringToFront();
            RefreshMemory();
            UpdateForeground();
            Invalidate();
        }

        private void ExitApplication()
        {
            allowExit = true;
            DisposeTray();
            Close();
        }

        // ------------------------------------------------------------------
        // Time, activity tracking and cleaning
        // ------------------------------------------------------------------

        private void TickTimerTick(object sender, EventArgs e)
        {
            tickCount++;
            UpdateForeground();
            DateTime now = DateTime.Now;

            if (config.AutoClean && !cleaning && nextAutoLocal != DateTime.MinValue && now >= nextAutoLocal)
            {
                StartClean(true);
            }

            if (Visible && page == 0)
            {
                if (tickCount % 2 == 0) RefreshMemory();
                Invalidate();
            }
        }

        private void UpdateForeground()
        {
            try
            {
                IntPtr h = Native.GetForegroundWindow();
                if (h == lastForegroundHwnd) return;
                lastForegroundHwnd = h;
                if (h == IntPtr.Zero) return;
                uint pid;
                Native.GetWindowThreadProcessId(h, out pid);
                if (pid == 0) return;
                string name = "";
                try
                {
                    using (Process p = Process.GetProcessById((int)pid)) name = p.ProcessName;
                }
                catch { }
                if (name.Length == 0) return;

                DateTime now = DateTime.Now;
                // The previous foreground app was in use until this very moment.
                if (foregroundName.Length > 0 &&
                    !string.Equals(foregroundName, selfName, StringComparison.OrdinalIgnoreCase) &&
                    !ProcessPolicy.IsAlwaysProtected(foregroundName))
                {
                    recentActive[foregroundName] = now;
                }
                foregroundName = name;
                if (!string.Equals(name, selfName, StringComparison.OrdinalIgnoreCase) &&
                    !ProcessPolicy.IsAlwaysProtected(name))
                {
                    recentActive[name] = now;
                }

                if (now - lastPrune > TimeSpan.FromMinutes(2))
                {
                    lastPrune = now;
                    PruneRecentActive(now);
                }
            }
            catch { }
        }

        private void PruneRecentActive(DateTime now)
        {
            List<string> remove = new List<string>();
            foreach (KeyValuePair<string, DateTime> kv in recentActive)
            {
                if (now - kv.Value > TimeSpan.FromMinutes(30)) remove.Add(kv.Key);
            }
            for (int i = 0; i < remove.Count; i++) recentActive.Remove(remove[i]);
        }

        private void RefreshMemory()
        {
            ulong t, a;
            if (Native.TryGetPhysicalMemory(out t, out a))
            {
                totalBytes = t;
                availBytes = a;
                memoryAvailable = true;
            }
            else
            {
                memoryAvailable = false;
            }
        }

        private void StartClean(bool automatic)
        {
            if (cleaning) return;
            cleaning = true;
            hoverId = "";
            pressedId = "";
            Invalidate();

            CleanOptions options = new CleanOptions();
            options.DeepClean = config.DeepClean;
            options.KillNonExcluded = config.KillNonExcluded;
            options.IsAdministrator = isAdmin;
            options.ForegroundName = foregroundName;
            options.RecentActive = new Dictionary<string, DateTime>(recentActive, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < config.Exclusions.Count; i++)
            {
                string n = ProcessPolicy.NormalizeExclusion(config.Exclusions[i]);
                if (n.Length > 0) options.Exclusions.Add(n);
            }
            bool manual = !automatic;

            Task<CleanResult>.Factory.StartNew(delegate
            {
                try
                {
                    CleanResult r = Cleaner.Clean(options);
                    r.Manual = manual;
                    return r;
                }
                catch (Exception ex)
                {
                    CleanResult r = new CleanResult();
                    r.Manual = manual;
                    r.Failed = 1;
                    r.DeepCleanRequested = options.DeepClean;
                    r.DeepCleanMessage = "清理过程出现错误：" + ex.Message;
                    return r;
                }
            }).ContinueWith(delegate(Task<CleanResult> t)
            {
                if (IsDisposed || !IsHandleCreated) return;
                try
                {
                    CleanResult r = t.IsFaulted || t.Result == null ? null : t.Result;
                    BeginInvoke(new Action(delegate { OnCleanFinished(r, automatic, manual); }));
                }
                catch { }
            });
        }

        private void OnCleanFinished(CleanResult result, bool automatic, bool manual)
        {
            cleaning = false;
            nextAutoLocal = DateTime.Now.AddMinutes(config.IntervalMinutes);
            if (result == null)
            {
                ShowToast("清理没有完成，请重试", true);
                Invalidate();
                return;
            }

            result.TimestampUtc = DateTime.UtcNow;
            config.HasLastClean = true;
            config.LastCleanUtc = result.TimestampUtc;
            config.LastCleanFreedBytes = result.FreedBytes;
            config.LastCleanProcessed = result.Processed;
            config.LastCleanSkipped = result.TotalSkipped;
            config.LastCleanTerminated = result.Terminated;
            config.LastCleanDeep = result.DeepCleanRequested && result.DeepCleanSucceeded;
            ConfigStore.Save(config);
            CleanLog.Append(result, automatic);
            RefreshMemory();
            UpdateTrayState();

            bool deepFailed = result.DeepCleanRequested && !result.DeepCleanSucceeded;
            if (deepFailed)
            {
                // The switches must never stay on while deep cleaning does not work.
                if (config.DeepClean || config.DeepPrerequisites)
                {
                    config.DeepClean = false;
                    config.DeepPrerequisites = false;
                    ConfigStore.Save(config);
                    Cleaner.RevokeDeepPrivilege();
                    DowngradeStartupForStandardClean();
                }
                const string deepMessage = "深度清理未生效，已自动关闭深度清理与前提并切换为标准清理";
                ShowToast(deepMessage, true);
                if (automatic && !Visible && tray != null)
                {
                    try { tray.ShowBalloonTip(3800, "LI清", deepMessage, ToolTipIcon.Warning); }
                    catch { }
                }
            }
            else if (manual && result.KillRequested && result.Terminated > 0)
            {
                string msg = "清理完成：结束 " + result.Terminated + " 个程序";
                if (result.TerminateFailed > 0) msg += "（" + result.TerminateFailed + " 个未能结束）";
                msg += "，释放 " + FormatUtil.FormatBytes(result.FreedBytes) + " 内存";
                ShowToast(msg, false);
            }
            else if (manual && result.KillRequested && result.Processed == 0 && result.Terminated == 0 && result.TerminateFailed == 0)
            {
                ShowToast("没有可结束的未排除程序，系统与安全软件均已受到保护", false);
            }
            else if (manual && result.KillRequested && result.Processed == 0 && result.Terminated == 0 && result.TerminateFailed > 0)
            {
                ShowToast("未能结束任何程序，部分程序权限不足或已被系统保护", true);
            }
            else if (manual && result.Processed == 0 && result.Failed == 0)
            {
                ShowToast("当前没有可清理的后台进程，活跃与关键进程均已跳过", false);
            }
            else if (manual && result.Failed > 0 && result.Processed == 0)
            {
                ShowToast("本次清理没有成功处理任何进程，可在设置中以管理员身份重启后重试", true);
            }

            if (automatic && config.NotifyOnClean && !Visible && tray != null && !deepFailed)
            {
                try
                {
                    if (result.FreedBytes > 0 || (result.KillRequested && result.Terminated > 0))
                    {
                        string msg = "自动清理完成，释放了 " + FormatUtil.FormatBytes(result.FreedBytes) + " 内存";
                        if (result.KillRequested) msg += "，结束 " + result.Terminated + " 个程序";
                        msg += result.KillRequested ? "。" : "（清理 " + result.Processed + " 个后台进程）。";
                        tray.ShowBalloonTip(3200, "LI清", msg, ToolTipIcon.None);
                    }
                }
                catch { }
            }
            Invalidate();
        }

        private void SetAutoClean(bool enabled, bool fromTray)
        {
            if (config.AutoClean == enabled) return;
            config.AutoClean = enabled;
            if (enabled) nextAutoLocal = DateTime.Now.AddMinutes(config.IntervalMinutes);
            ConfigStore.Save(config);
            UpdateTrayState();
            if (!fromTray) ShowToast(enabled ? "自动清理已开启" : "自动清理已关闭", false);
            else if (tray != null)
            {
                try
                {
                    tray.ShowBalloonTip(2200, "LI清",
                        enabled ? "自动清理已开启，每 " + config.IntervalMinutes + " 分钟执行一次。" : "自动清理已暂停。",
                        ToolTipIcon.None);
                }
                catch { }
            }
            Invalidate();
        }

        private void SetInterval(int minutes)
        {
            if (config.IntervalMinutes == minutes) return;
            config.IntervalMinutes = minutes;
            nextAutoLocal = DateTime.Now.AddMinutes(minutes);
            ConfigStore.Save(config);
            UpdateTrayState();
            Invalidate();
        }

        private void SaveConfigQuietly()
        {
            ConfigStore.Save(config);
        }

        // ------------------------------------------------------------------
        // Toasts, layout helpers and hit testing
        // ------------------------------------------------------------------

        private float S(float logical) { return logical * scale; }

        private RectangleF R(float x, float y, float w, float h)
        {
            return new RectangleF(x * scale, y * scale, w * scale, h * scale);
        }

        private void ShowToast(string message, bool error)
        {
            toastMessage = message ?? "";
            toastError = error;
            if (toastTimer != null)
            {
                toastTimer.Stop();
                toastTimer.Interval = 3000;
                toastTimer.Start();
            }
            Invalidate();
        }

        private List<HitTarget> BuildHits()
        {
            List<HitTarget> list = new List<HitTarget>();
            list.Add(new HitTarget("win.min", UiTheme.W - 92f, 0f, 46f, 38f));
            list.Add(new HitTarget("win.close", UiTheme.W - 46f, 0f, 46f, 38f));
            for (int i = 0; i < 3; i++)
                list.Add(new HitTarget("nav." + i, 14f, 112f + i * 52f, 168f, 44f));

            if (page == 0)
            {
                float lastX = 558f, lastY = 104f, rightW = 374f;
                if (!cleaning) list.Add(new HitTarget("clean.now", lastX + rightW - 24f - 126f, lastY + 110f, 126f, 36f));
                list.Add(new HitTarget("auto.toggle", 858f, 291f, 54f, 32f));
                int[] mins = AppConfig.AllowedIntervals;
                for (int i = 0; i < mins.Length; i++)
                    list.Add(new HitTarget("int." + mins[i], 582f + i * 81.5f, 350f, 81.5f, 34f));
                list.Add(new HitTarget("manage.exclusions", 820f, 462f, 92f, 36f));
            }
            else if (page == 1)
            {
                list.Add(new HitTarget("ex.add", 516f, 172f, 64f, 40f));
                list.Add(new HitTarget("ex.input.focus", 248f, 172f, 258f, 40f));
                for (int row = 0; row < ExVisibleRows; row++)
                {
                    int idx = exScroll + row;
                    if (idx >= config.Exclusions.Count) break;
                    float y = ExListTop + row * ExRowHeight;
                    list.Add(new HitTarget("ex.remove." + idx, 518f, y + 8f, 54f, 26f));
                }
                list.Add(new HitTarget("sug.refresh", 840f, 124f, 68f, 24f));
                list.Add(new HitTarget("sug.mode.0", 644f, 150f, 132f, 26f));
                list.Add(new HitTarget("sug.mode.1", 776f, 150f, 132f, 26f));
                for (int row = 0; row < SugVisibleRows; row++)
                {
                    int idx = sugScroll + row;
                    if (idx >= displayRows.Count) break;
                    RunningRow info = displayRows[idx];
                    float y = SugListTop + row * SugRowHeight;
                    if (info.IsGroup)
                        list.Add(new HitTarget("sug.row." + idx, 644f, y + 1f, 200f, 39f));
                    if (!info.IsProtected && !info.IsExcluded)
                        list.Add(new HitTarget("sug.add." + idx, 846f, y + 6f, 56f, 26f));
                }
            }
            else if (page == 2)
            {
                list.Add(new HitTarget("set.startup", 236f, 110f, 684f, 46f));
                list.Add(new HitTarget("set.tray", 236f, 156f, 684f, 46f));
                list.Add(new HitTarget("set.notify", 236f, 202f, 684f, 46f));
                list.Add(new HitTarget("set.kill", 236f, 248f, 684f, 46f));
                list.Add(new HitTarget("set.deep", 236f, 322f, 684f, 60f));
                list.Add(new HitTarget("set.prereq", 236f, 384f, 684f, 62f));
                if (!isAdmin) list.Add(new HitTarget("set.elevate", 754f, 470f, 154f, 34f));
                list.Add(new HitTarget("set.reset", 248f, 522f, 128f, 34f));
                list.Add(new HitTarget("set.folder", 386f, 522f, 132f, 34f));
                list.Add(new HitTarget("set.exit", 800f, 522f, 108f, 34f));
            }
            return list;
        }

        private HitTarget HitTest(PointF logicalPoint)
        {
            List<HitTarget> list = BuildHits();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i].Bounds.Contains(logicalPoint)) return list[i];
            }
            return null;
        }

        private PointF ToLogical(Point p)
        {
            return new PointF(p.X / scale, p.Y / scale);
        }

        private bool IsHover(string id) { return hoverId == id; }
        private bool IsPressed(string id) { return pressedId == id; }

        private void MainFormMouseMove(object sender, MouseEventArgs e)
        {
            PointF lp = ToLogical(e.Location);
            HitTarget hit = HitTest(lp);
            string id = hit != null ? hit.Id : "";
            if (id != hoverId)
            {
                hoverId = id;
                Cursor = id.Length > 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        private void MainFormMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            PointF lp = ToLogical(e.Location);
            HitTarget hit = HitTest(lp);
            if (hit != null)
            {
                pressedId = hit.Id;
                Invalidate();
                return;
            }
            if (lp.Y < 42f)
            {
                Native.ReleaseCapture();
                Native.SendMessage(Handle, Native.WmNcLButtonDown, new IntPtr(Native.HtCaption), IntPtr.Zero);
            }
        }

        private void MainFormMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (pressedId.Length == 0) return;
            string id = pressedId;
            pressedId = "";
            PointF lp = ToLogical(e.Location);
            HitTarget hit = HitTest(lp);
            if (hit != null && hit.Id == id)
            {
                HandleClick(id);
            }
            else Invalidate();
        }

        private void MainFormMouseWheel(object sender, MouseEventArgs e)
        {
            if (page != 1) return;
            PointF lp = ToLogical(e.Location);
            if (lp.X >= 248f && lp.X <= 580f && lp.Y >= ExListTop && lp.Y <= ExListTop + ExVisibleRows * ExRowHeight)
            {
                int max = Math.Max(0, config.Exclusions.Count - ExVisibleRows);
                int next = exScroll - Math.Sign(e.Delta);
                if (next < 0) next = 0;
                if (next > max) next = max;
                if (next != exScroll)
                {
                    exScroll = next;
                    hoverId = "";
                    Invalidate();
                }
            }
            else if (lp.X >= 620f && lp.X <= 932f && lp.Y >= SugListTop && lp.Y <= SugListTop + SugVisibleRows * SugRowHeight)
            {
                int max = Math.Max(0, displayRows.Count - SugVisibleRows);
                int notches = Math.Max(1, Math.Abs(e.Delta) / 120);
                int step = displayRows.Count > SugVisibleRows * 2 ? 2 : 1;
                int next = sugScroll - Math.Sign(e.Delta) * step * notches;
                if (next < 0) next = 0;
                if (next > max) next = max;
                if (next != sugScroll)
                {
                    sugScroll = next;
                    hoverId = "";
                    Invalidate();
                }
            }
        }

        private void HandleClick(string id)
        {
            if (id == "win.min") { HideToTray(false); return; }
            if (id == "win.close") { Close(); return; }
            if (id.StartsWith("nav."))
            {
                int p;
                if (int.TryParse(id.Substring(4), out p)) SwitchPage(p);
                return;
            }
            if (id == "clean.now") { StartClean(false); return; }
            if (id == "auto.toggle") { SetAutoClean(!config.AutoClean, false); return; }
            if (id.StartsWith("int."))
            {
                int m;
                if (int.TryParse(id.Substring(4), out m)) SetInterval(m);
                return;
            }
            if (id == "manage.exclusions") { SwitchPage(1); return; }

            if (page == 1)
            {
                if (id == "ex.add") { AddExclusionFromInput(); return; }
                if (id == "ex.input.focus") { exInput.Focus(); return; }
                if (id == "sug.refresh") { sugScroll = 0; RefreshSuggestions(); ShowToast("已刷新正在运行的程序", false); Invalidate(); return; }
                if (id == "sug.mode.0" || id == "sug.mode.1")
                {
                    int newMode = id == "sug.mode.1" ? 1 : 0;
                    if (runMode != newMode)
                    {
                        runMode = newMode;
                        sugScroll = 0;
                        RebuildDisplayRows();
                        Invalidate();
                    }
                    return;
                }
                if (id.StartsWith("sug.row."))
                {
                    int idx;
                    if (int.TryParse(id.Substring(8), out idx) && idx >= 0 && idx < displayRows.Count && displayRows[idx].IsGroup)
                    {
                        string key = displayRows[idx].GroupKey;
                        if (!expandedGroups.Remove(key)) expandedGroups.Add(key);
                        RebuildDisplayRows();
                        Invalidate();
                    }
                    return;
                }
                if (id.StartsWith("ex.remove."))
                {
                    int idx;
                    if (int.TryParse(id.Substring(10), out idx) && idx >= 0 && idx < config.Exclusions.Count)
                    {
                        string name = config.Exclusions[idx];
                        config.RemoveExclusion(name);
                        int max = Math.Max(0, config.Exclusions.Count - ExVisibleRows);
                        if (exScroll > max) exScroll = max;
                        SaveConfigQuietly();
                        RefreshSuggestions();
                        ShowToast("已移出排除名单：" + name, false);
                        Invalidate();
                    }
                    return;
                }
                if (id.StartsWith("sug.add."))
                {
                    int idx;
                    if (int.TryParse(id.Substring(8), out idx) && idx >= 0 && idx < displayRows.Count)
                    {
                        AddExclusionFromSuggestion(idx);
                    }
                    return;
                }
                return;
            }

            if (page == 2)
            {
                if (id == "set.startup")
                {
                    ToggleStartup();
                    return;
                }
                if (id == "set.tray")
                {
                    config.MinimizeToTray = !config.MinimizeToTray;
                    SaveConfigQuietly();
                    ShowToast(config.MinimizeToTray ? "关闭窗口时将最小化到托盘" : "关闭窗口时将直接退出程序", false);
                    Invalidate();
                    return;
                }
                if (id == "set.notify")
                {
                    config.NotifyOnClean = !config.NotifyOnClean;
                    SaveConfigQuietly();
                    ShowToast(config.NotifyOnClean ? "后台清理完成后会发送通知" : "已关闭后台清理通知", false);
                    Invalidate();
                    return;
                }
                if (id == "set.kill")
                {
                    ToggleKillNonExcluded();
                    return;
                }
                if (id == "set.deep")
                {
                    ToggleDeepClean();
                    return;
                }
                if (id == "set.prereq")
                {
                    ToggleDeepPrerequisites();
                    return;
                }
                if (id == "set.elevate") { Elevate(); return; }
                if (id == "set.reset") { ResetSettings(); return; }
                if (id == "set.folder") { OpenDataFolder(); return; }
                if (id == "set.exit") { ExitApplication(); return; }
            }
        }

        private void SwitchPage(int newPage)
        {
            if (newPage < 0 || newPage > 2) return;
            page = newPage;
            hoverId = "";
            pressedId = "";
            ActiveControl = null;
            exInput.Visible = (page == 1);
            if (page == 1)
            {
                RefreshSuggestions();
                exInput.BringToFront();
                ApplyCueBanner();
                int max = Math.Max(0, config.Exclusions.Count - ExVisibleRows);
                if (exScroll > max) exScroll = max;
                if (exScroll < 0) exScroll = 0;
            }
            Invalidate();
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (page == 1 && ActiveControl == exInput && (keyData == Keys.Enter || keyData == Keys.Return))
            {
                AddExclusionFromInput();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (page == 1 && ActiveControl == exInput && (keyData == Keys.Enter || keyData == Keys.Return))
            {
                AddExclusionFromInput();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WmAppOpen)
            {
                ShowFromTray();
                return;
            }
            if (m.Msg == Native.WmAppClean)
            {
                ShowFromTray();
                StartClean(false);
                return;
            }
            base.WndProc(ref m);
        }
    }
}
