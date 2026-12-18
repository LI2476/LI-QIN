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
        // v2.3: fit factors map the fixed logical design (UiTheme.W x UiTheme.H) onto
        // the actual client size, so resizing scales the whole UI instead of clipping.
        private float viewFitX = 1f;
        private float viewFitY = 1f;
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
        private ToolStripMenuItem trayOpenItem;
        private ToolStripMenuItem trayCleanItem;
        private ToolStripMenuItem trayExitItem;
        private bool allowExit = false;
        private bool exitingForElevation = false;
        private string deepPolicyMessage = "";
        private bool deepPolicyError = false;
        private bool cleaning = false;
        private bool firstHideHintShown = false;
        private bool startupEnabled = false;
        private Size appliedRegionSize = Size.Empty;
#if EDITION_FULL
        private int eggClickCount = 0;
        private DateTime eggLastClick = DateTime.MinValue;
#endif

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
            Loc.SetLanguage(config.Language);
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
                IntPtr hi = Native.ExtractIconHandle(Application.ExecutablePath, 64);
                if (hi != IntPtr.Zero)
                {
                    try
                    {
                        using (Icon tmp = Icon.FromHandle(hi))
                            appIcon = (Icon)tmp.Clone();
                    }
                    finally { Native.DestroyIcon(hi); }
                }
            }
            catch { }
            if (appIcon == null)
            {
                try { appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
                catch { appIcon = null; }
            }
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
            ApplyAppearance();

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
                    Native.SendMessageCue(exInput.Handle, 0x1501, new IntPtr(1), Loc.T("输入程序名，如 chrome", "Type a program name, e.g. chrome"));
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
            trayOpenItem = new ToolStripMenuItem(Loc.T("打开主界面", "Open Window"));
            trayOpenItem.Font = new Font(trayOpenItem.Font, FontStyle.Bold);
            trayOpenItem.Click += delegate { ShowFromTray(); };
            trayCleanItem = new ToolStripMenuItem(Loc.T("立即清理", "Clean Now"));
            trayCleanItem.Click += delegate { StartClean(false); };
            trayAutoItem = new ToolStripMenuItem(Loc.T("自动清理", "Auto Clean"));
            trayAutoItem.CheckOnClick = false;
            trayAutoItem.Click += delegate { SetAutoClean(!config.AutoClean, true); };
            trayExitItem = new ToolStripMenuItem(Loc.T("退出", "Exit"));
            trayExitItem.Click += delegate { ExitApplication(); };
            trayMenu.Items.Add(trayOpenItem);
            trayMenu.Items.Add(trayCleanItem);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(trayAutoItem);
            trayMenu.Items.Add(new ToolStripSeparator());
            trayMenu.Items.Add(trayExitItem);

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
                ? Loc.F("LI清 · 每 {0} 分钟自动清理", "LI清 · Auto clean every {0} min", config.IntervalMinutes)
                : Loc.T("LI清 · 自动清理已关闭", "LI清 · Auto clean off");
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
                if (backgroundImage != null)
                {
                    try { backgroundImage.Dispose(); } catch { }
                    backgroundImage = null;
                }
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
            Native.EnableResize(Handle);
            try
            {
                MinimumSize = new Size((int)Math.Round(760f * scale), (int)Math.Round(500f * scale));
            }
            catch { }
            ApplyEndfieldChrome();
            appliedRegionSize = Size.Empty;
            ApplyRoundedRegion();
            ApplyCueBanner();
        }

        private void ApplyEndfieldChrome()
        {
            if (!IsHandleCreated) return;
            try
            {
                if (UiTheme.Endfield)
                {
                    Native.TrySetDarkTitleBar(Handle, true);
                    if (tray != null) tray.Text = "LI清 · 终末地";
                }
                else
                {
                    Native.TrySetDarkTitleBar(Handle, UiTheme.IsDark);
                }
            }
            catch { }
        }



        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // v2.3: recompute the fit so the design surface scales to the new client
            // size. Painting applies this transform; hit testing uses ToLogical.
            if (ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                float designW = UiTheme.W * scale;
                float designH = UiTheme.H * scale;
                viewFitX = ClientSize.Width / designW;
                viewFitY = ClientSize.Height / designH;
                if (viewFitX <= 0) viewFitX = 1f;
                if (viewFitY <= 0) viewFitY = 1f;
            }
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
#if EDITION_FULL
            if (EditionInfo.IsFull && config.AutoUpdateCheck) BeginUpdateCheck(true);
#endif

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
                        Loc.T("已最小化到托盘，将在后台继续自动清理内存。右键托盘图标可退出。", "Minimized to the tray and still auto-cleaning. Right-click the tray icon to exit."), ToolTipIcon.None);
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
                    r.DeepCleanMessage = Loc.T("清理过程出现错误：", "Cleaning error: ") + ex.Message;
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
                ShowToast(Loc.T("清理没有完成，请重试", "Cleaning didn't finish. Please try again."), true);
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
                string deepMessage = Loc.T("深度清理未生效，已自动关闭深度清理与前提并切换为标准清理", "Deep clean didn't take effect. Deep clean and its prerequisites were turned off; switched to standard cleaning.");
                ShowToast(deepMessage, true);
                if (automatic && !Visible && tray != null)
                {
                    try { tray.ShowBalloonTip(3800, "LI清", deepMessage, ToolTipIcon.Warning); }
                    catch { }
                }
            }
            else if (manual && result.KillRequested && result.Terminated > 0)
            {
                string msg = Loc.F("清理完成：结束 {0} 个程序", "Cleaning complete: closed {0} program(s)", result.Terminated);
                if (result.TerminateFailed > 0)
                    msg += Loc.F("（{0} 个未能结束）", " ({0} could not be closed)", result.TerminateFailed);
                msg += Loc.F("，释放 {0} 内存", ", freed {0}", FormatUtil.FormatBytes(result.FreedBytes));
                ShowToast(msg, false);
            }
            else if (manual && result.KillRequested && result.Processed == 0 && result.Terminated == 0 && result.TerminateFailed == 0)
            {
                ShowToast(Loc.T("没有可结束的未排除程序，系统与安全软件均已受到保护", "No eligible non-excluded programs to close. System and security software stayed protected."), false);
            }
            else if (manual && result.KillRequested && result.Processed == 0 && result.Terminated == 0 && result.TerminateFailed > 0)
            {
                ShowToast(Loc.T("未能结束任何程序，部分程序权限不足或已被系统保护", "Could not close any program. Some need higher permissions or are protected by Windows."), true);
            }
            else if (manual && result.Processed == 0 && result.Failed == 0)
            {
                ShowToast(Loc.T("当前没有可清理的后台进程，活跃与关键进程均已跳过", "No background processes to trim. Active and critical processes were skipped."), false);
            }
            else if (manual && result.Failed > 0 && result.Processed == 0)
            {
                ShowToast(Loc.T("本次清理没有成功处理任何进程，可在设置中以管理员身份重启后重试", "No process was handled. Try restarting as administrator from Settings."), true);
            }

            if (automatic && config.NotifyOnClean && !Visible && tray != null && !deepFailed)
            {
                try
                {
                    if (result.FreedBytes > 0 || (result.KillRequested && result.Terminated > 0))
                    {
                        string msg = result.KillRequested
                            ? Loc.F("自动清理完成，释放了 {0} 内存，结束 {1} 个程序。", "Auto clean finished: freed {0}, closed {1} program(s).", FormatUtil.FormatBytes(result.FreedBytes), result.Terminated)
                            : Loc.F("自动清理完成，释放了 {0} 内存（清理 {1} 个后台进程）。", "Auto clean finished: freed {0} ({1} background processes trimmed).", FormatUtil.FormatBytes(result.FreedBytes), result.Processed);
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
            if (!fromTray)
                ShowToast(enabled ? Loc.T("自动清理已开启", "Auto clean turned on") : Loc.T("自动清理已关闭", "Auto clean turned off"), false);
            else if (tray != null)
            {
                try
                {
                    tray.ShowBalloonTip(2200, "LI清",
                        enabled
                            ? Loc.F("自动清理已开启，每 {0} 分钟执行一次。", "Auto clean turned on. Runs every {0} min.", config.IntervalMinutes)
                            : Loc.T("自动清理已暂停。", "Auto clean paused."),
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
            list.Add(new HitTarget("link.github", 14f, 306f, 168f, 44f));
            list.Add(new HitTarget("link.qq", 14f, 358f, 168f, 44f));
            list.Add(new HitTarget("lang.zh", 14f, 442f, 84f, 32f));
            list.Add(new HitTarget("lang.en", 98f, 442f, 84f, 32f));
            if (EditionInfo.IsFull) list.Add(new HitTarget("brand.logo", 14f, 18f, 48f, 48f));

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
                if (EditionInfo.IsFull)
                {
                    list.Add(new HitTarget("set.tab.0", 631f, 42f, 92f, 32f));
                    list.Add(new HitTarget("set.tab.1", 728f, 42f, 92f, 32f));
#if EDITION_FULL
                    list.Add(new HitTarget("set.tab.2", 825f, 42f, 92f, 32f));
#endif
                    if (settingsTab == 1)
                    {
                        if (config.EndfieldUnlocked)
                            list.Add(new HitTarget("set.style.endfield", 778f, 118f, 132f, 26f));
                        for (int i = 0; i < ThemeManager.Styles.Length; i++)
                            list.Add(new HitTarget("set.style." + ThemeManager.Styles[i], 248f + i * 170f, 166f, 158f, 46f));
                        for (int i = 0; i < ThemeManager.Appearances.Length; i++)
                            list.Add(new HitTarget("set.appearance." + ThemeManager.Appearances[i], 350f + i * 114f, 215f, 112f, 34f));
                        for (int i = 0; i < ThemeManager.Presets.Length; i++)
                            list.Add(new HitTarget("set.theme." + ThemeManager.Presets[i], 248f + i * 132f, 322f, 124f, 40f));
                        for (int i = 0; i < ThemeManager.Accents.Length; i++)
                            list.Add(new HitTarget("set.accent." + i, 245f + i * 46f, 386f, 32f, 32f));
                        list.Add(new HitTarget("set.bg.choose", 248f, 444f, 150f, 32f));
                        list.Add(new HitTarget("set.bg.clear", 408f, 444f, 110f, 32f));
                        list.Add(new HitTarget("set.opacity.track", OpacityTrackX0 - 12f, OpacityTrackY - 16f, OpacityTrackX1 - OpacityTrackX0 + 24f, 32f));
                        return list;
                    }
                    if (settingsTab == 2)
                    {
                        list.Add(new HitTarget("set.update.toggle", 236f, 146f, 684f, 46f));
                        list.Add(new HitTarget("set.update.check", 752f, 204f, 148f, 30f));
                        list.Add(new HitTarget("set.update.open", 604f, 204f, 140f, 30f));
                        list.Add(new HitTarget("set.stats.refresh", 800f, 242f, 92f, 30f));
                        list.Add(new HitTarget("set.update.mirror", 788f, 316f, 118f, 30f));
                        return list;
                    }
                }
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
            // v2.3: inverse of the OnPaint view-fit transform.
            float fx = viewFitX > 0f ? viewFitX : 1f;
            float fy = viewFitY > 0f ? viewFitY : 1f;
            return new PointF(p.X / (scale * fx), p.Y / (scale * fy));
        }

        private bool IsHover(string id) { return hoverId == id; }
        private bool IsPressed(string id) { return pressedId == id; }

        private void UpdateOpacityFromMouse(float logicalX)
        {
            float ratio = (logicalX - OpacityTrackX0) / (OpacityTrackX1 - OpacityTrackX0);
            if (ratio < 0f) ratio = 0f;
            if (ratio > 1f) ratio = 1f;
            int pct = (int)Math.Round(ratio * 100f);
            if (AppConfig.ClampOpacity(pct) == AppConfig.ClampOpacity(config.WindowOpacity)) return;
            SetWindowOpacity(pct);
        }

        private void MainFormMouseMove(object sender, MouseEventArgs e)
        {
            PointF lp = ToLogical(e.Location);
            if (opacityDragging)
            {
                UpdateOpacityFromMouse(lp.X);
                return;
            }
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
                if (hit.Id == "set.opacity.track")
                {
                    opacityDragging = true;
                    try { Capture = true; } catch { }
                    UpdateOpacityFromMouse(lp.X);
                }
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
            if (opacityDragging)
            {
                opacityDragging = false;
                try { Capture = false; } catch { }
                Invalidate();
                return;
            }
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

        private void OpenExternalLink(string url, string label)
        {
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch
            {
                try { Clipboard.SetText(url); } catch { }
                ShowToast(Loc.F("打开 {0} 失败，链接已复制", "Could not open {0}; link copied", label), true);
            }
        }

        private void RefreshLanguageUi()
        {
            if (trayOpenItem != null) trayOpenItem.Text = Loc.T("打开主界面", "Open Window");
            if (trayCleanItem != null) trayCleanItem.Text = Loc.T("立即清理", "Clean Now");
            if (trayAutoItem != null) trayAutoItem.Text = Loc.T("自动清理", "Auto Clean");
            if (trayExitItem != null) trayExitItem.Text = Loc.T("退出", "Exit");
            if (exInput != null && exInput.IsHandleCreated) ApplyCueBanner();
#if EDITION_FULL
            RefreshUpdatePageLanguage();
#endif
            UpdateTrayState();
            hoverId = "";
            pressedId = "";
            Invalidate();
        }

        private void SetAppLanguage(string code)
        {
            string norm = Loc.NormalizeLanguage(code);
            if (config.Language == norm) return;
            config.Language = norm;
            Loc.SetLanguage(norm);
            SaveConfigQuietly();
            RefreshLanguageUi();
            ShowToast(Loc.T("已切换为中文", "Switched to English"), false);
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
            if (id == "link.github") { OpenExternalLink(EditionInfo.RepoUrl, "GitHub"); return; }
            if (id == "link.qq") { OpenExternalLink("https://user.qzone.qq.com/2476540341", Loc.T("QQ 主页", "QQ Profile")); return; }
            if (id == "lang.zh") { SetAppLanguage("zh"); return; }
            if (id == "lang.en") { SetAppLanguage("en"); return; }
            if (id == "brand.logo")
            {
#if EDITION_FULL
                HandleBrandClick();
#else
                OpenExternalLink(EditionInfo.RepoUrl, "GitHub");
#endif
                return;
            }

            if (page == 1)
            {
                if (id == "ex.add") { AddExclusionFromInput(); return; }
                if (id == "ex.input.focus") { exInput.Focus(); return; }
                if (id == "sug.refresh") { sugScroll = 0; RefreshSuggestions(); ShowToast(Loc.T("已刷新正在运行的程序", "Running programs refreshed"), false); Invalidate(); return; }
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
                        ShowToast(Loc.F("已移出排除名单：{0}", "Removed from exclusions: {0}", name), false);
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
                if (id == "set.tab.0" || id == "set.tab.1" || id == "set.tab.2")
                {
                    int wanted;
                    settingsTab = int.TryParse(id.Substring("set.tab.".Length), out wanted) && wanted >= 0 && wanted <= 2 ? wanted : 0;
#if EDITION_FULL
                    if (settingsTab == 2) BeginStatsRefresh();
#endif
                    Invalidate();
                    return;
                }
                if (id.StartsWith("set.style."))
                {
                    SelectUiStyle(id.Substring("set.style.".Length));
                    return;
                }
                if (id == "set.update.mirror")
                {
                    OpenMirrorDownload();
                    return;
                }
                if (id.StartsWith("set.appearance."))
                {
                    SelectAppearanceMode(id.Substring("set.appearance.".Length));
                    return;
                }
                if (id.StartsWith("set.theme."))
                {
                    SelectThemePreset(id.Substring("set.theme.".Length));
                    return;
                }
                if (id.StartsWith("set.accent."))
                {
                    int ai;
                    if (int.TryParse(id.Substring("set.accent.".Length), out ai) && ai >= 0 && ai < ThemeManager.Accents.Length)
                        SelectAccent(ThemeManager.Accents[ai]);
                    return;
                }
                if (id == "set.bg.choose") { ChooseBackground(); return; }
                if (id == "set.bg.clear") { ClearBackground(); return; }
#if EDITION_FULL
                if (id == "set.update.toggle") { ToggleAutoUpdate(); return; }
#endif
#if EDITION_FULL
                if (id == "set.update.check") { BeginUpdateCheck(false); return; }
#endif
#if EDITION_FULL
                if (id == "set.update.open") { OpenUpdatePage(); return; }
#endif
#if EDITION_FULL
                if (id == "set.stats.refresh") { BeginStatsRefresh(); return; }
#endif
                if (id == "set.startup")
                {
                    ToggleStartup();
                    return;
                }
                if (id == "set.tray")
                {
                    config.MinimizeToTray = !config.MinimizeToTray;
                    SaveConfigQuietly();
                    ShowToast(config.MinimizeToTray ? Loc.T("关闭窗口时将最小化到托盘", "Closing the window will minimize it to the tray") : Loc.T("关闭窗口时将直接退出程序", "Closing the window will exit the app"), false);
                    Invalidate();
                    return;
                }
                if (id == "set.notify")
                {
                    config.NotifyOnClean = !config.NotifyOnClean;
                    SaveConfigQuietly();
                    ShowToast(config.NotifyOnClean ? Loc.T("后台清理完成后会发送通知", "A notification will appear after background cleaning") : Loc.T("已关闭后台清理通知", "Background cleaning notifications are off"), false);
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

#if EDITION_FULL
        private void HandleBrandClick()
        {
            if (!EditionInfo.IsFull) return;
            DateTime now = DateTime.Now;
            if (eggClickCount > 0 && (now - eggLastClick) > EasterEgg.ClickWindow) eggClickCount = 0;
            eggLastClick = now;
            eggClickCount++;
            if (eggClickCount >= EasterEgg.RequiredClicks)
            {
                eggClickCount = 0;
                ShowEasterEggDialog();
            }
        }

        private void ShowEasterEggDialog()
        {
            if (!EditionInfo.IsFull) return;
            using (EasterEggDialog dlg = new EasterEggDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.Unlocked)
                    UnlockEndfield();
            }
            Invalidate();
        }
#endif

        private void OpenMirrorDownload()
        {
#if EDITION_FULL
            try { Clipboard.SetText(EditionInfo.MirrorPassword); } catch { }
            OpenExternalLink(EditionInfo.MirrorDownloadUrl, Loc.T("备用下载", "backup download"));
            ShowToast(Loc.T("已打开备用下载，提取密码已复制：808w", "Backup download opened; password copied: 808w"), false);
#endif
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
#if EDITION_FULL
            if (page == 2 && EditionInfo.IsFull && settingsTab == 2) BeginStatsRefresh();
#endif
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
            // v2.3: borderless window edge resizing. Let Windows own the resize
            // gesture; our paint/region logic adapts through OnResize.
            if (m.Msg == Native.WmNcHitTest && IsHandleCreated)
            {
                int sx = unchecked((short)(long)m.LParam);
                int sy = unchecked((short)(((long)m.LParam) >> 16));
                int edge = Math.Max(4, (int)Math.Round(6f * scale));
                int hit = Native.ResizeHitTest(Handle, sx, sy, edge);
                if (hit != 0)
                {
                    m.Result = new IntPtr(hit);
                    return;
                }
            }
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
            if (m.Msg == 0x001A && config != null && IsHandleCreated && !IsDisposed)
            {
                base.WndProc(ref m);
                if (ThemeManager.NormalizeAppearance(config.AppearanceMode) == "auto")
                {
                    ApplyAppearance();
                    Invalidate(true);
                }
                return;
            }
            base.WndProc(ref m);
        }
    }
}
