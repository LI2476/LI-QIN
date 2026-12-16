using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace QingFengMem
{
    internal sealed partial class MainForm
    {
        private void PaintSettings(Graphics g)
        {
            // Card A: general options (four compact rows so the card height stays unchanged).
            RectangleF cardA = R(224, 108, 708, 196);
            UiTheme.DrawCard(g, cardA, S(18), scale);

            PaintSettingRow(g, 112f, "set.startup", "开机自动启动",
                "登录 Windows 后在托盘静默运行，不弹出主界面", startupEnabled, true);
            PaintSettingRow(g, 158f, "set.tray", "关闭窗口时最小化到托盘",
                "关闭主界面后继续在后台自动清理内存", config.MinimizeToTray, true);
            PaintSettingRow(g, 204f, "set.notify", "清理完成后显示通知",
                "后台自动清理释放内存后，发送系统托盘提醒", config.NotifyOnClean, true);
            PaintSettingRow(g, 250f, "set.kill", "清理时结束未排除程序",
                "开启后清理会结束当前用户的普通程序；系统、安全与关键程序始终保护", config.KillNonExcluded, true);

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
            {
                g.DrawLine(divider, S(260), S(157), S(908), S(157));
                g.DrawLine(divider, S(260), S(203), S(908), S(203));
                g.DrawLine(divider, S(260), S(249), S(908), S(249));
            }

            // Card B: cleaning depth, prerequisites, elevation and actions.
            RectangleF cardB = R(224, 316, 708, 268);
            UiTheme.DrawCard(g, cardB, S(18), scale);

            bool deepHover = IsHover("set.deep");
            if (deepHover)
                UiTheme.FillRound(g, R(242, 322, 672, 58), S(12), UiTheme.RowHover);
            UiTheme.Text(g, "深度清理", UiTheme.Font(9.8f, FontStyle.Bold), UiTheme.Ink,
                R(260, 326, 400, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, isAdmin
                    ? "每次清理同时清空 Windows 备用内存缓存；开启时会立即验证是否生效"
                    : "每次清理同时清空 Windows 备用内存缓存；开启时会请求管理员权限并自动验证",
                UiTheme.Font(8.4f, FontStyle.Regular), UiTheme.TextMuted,
                R(260, 348, 590, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
            DrawToggle(g, 862, 334, config.DeepClean, true, deepHover);

            bool prereqHover = IsHover("set.prereq");
            if (prereqHover)
                UiTheme.FillRound(g, R(242, 384, 672, 58), S(12), UiTheme.RowHover);
            UiTheme.Text(g, "深度清理前提", UiTheme.Font(9.8f, FontStyle.Bold), UiTheme.Ink,
                R(260, 388, 400, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, config.DeepPrerequisites && isAdmin
                    ? "已配置管理员权限与所需系统特权，可随时开启深度清理"
                    : "一键配置管理员权限与所需系统特权，开启后自动验证并生效",
                UiTheme.Font(8.4f, FontStyle.Regular), UiTheme.TextMuted,
                R(260, 410, 590, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
            bool prereqOn = config.DeepPrerequisites && isAdmin;
            DrawToggle(g, 862, 396, prereqOn, true, prereqHover);

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
                g.DrawLine(divider, S(248), S(450), S(908), S(450));

            // Admin row.
            UiTheme.Text(g, "管理员权限", UiTheme.Font(9.8f, FontStyle.Bold), UiTheme.Ink,
                R(248, 458, 260, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, isAdmin
                    ? "已获得管理员权限，可清理更多后台进程；深度清理前提会自动验证"
                    : "当前为标准权限；开启深度清理或切换权限时会请求管理员授权",
                UiTheme.Font(8.4f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 480, 490, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);

            if (isAdmin)
            {
                RectangleF pill = R(758, 467, 150, 30);
                UiTheme.FillRound(g, pill, S(15), UiTheme.AccentSoft);
                Icons.Check(g, R(770, 475, 14, 14), UiTheme.AccentDark);
                UiTheme.Text(g, "管理员权限已开启", UiTheme.Font(8.5f, FontStyle.Bold), UiTheme.AccentDark,
                    R(786, 467, 116, 30), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }
            else
            {
                DrawSoftPrimaryButton(g, new RectangleF(754, 470, 154, 34), "以管理员身份重启", "set.elevate");
            }

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
                g.DrawLine(divider, S(248), S(508), S(908), S(508));

            // Bottom actions.
            DrawOutlineButton(g, new RectangleF(248, 522, 128, 34), "恢复默认设置", "set.reset",
                UiTheme.TextSecondary, UiTheme.InputBorder, Color.FromArgb(244, 248, 249));
            DrawOutlineButton(g, new RectangleF(386, 522, 132, 34), "打开数据目录", "set.folder",
                UiTheme.TextSecondary, UiTheme.InputBorder, Color.FromArgb(244, 248, 249));
            DrawOutlineButton(g, new RectangleF(800, 522, 108, 34), "退出程序", "set.exit",
                UiTheme.Danger, Color.FromArgb(243, 214, 215), UiTheme.DangerSoft);

            UiTheme.Text(g, "所有设置都会立即保存；深度清理前提与深度清理都会在验证生效后保持开启。", UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(224, 598, 708, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void PaintSettingRow(Graphics g, float y, string hitId, string title, string desc, bool on, bool enabled)
        {
            if (IsHover(hitId))
                UiTheme.FillRound(g, R(242, y - 1, 672, 45), S(12), UiTheme.RowHover);
            UiTheme.Text(g, title, UiTheme.Font(9.4f, FontStyle.Bold), UiTheme.Ink,
                R(260, y + 3, 520, 21), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, desc, UiTheme.Font(8.1f, FontStyle.Regular), UiTheme.TextMuted,
                R(260, y + 22, 580, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
            DrawToggle(g, 862, y + 10, on, enabled, IsHover(hitId));
        }

        private void ToggleKillNonExcluded()
        {
            if (config.KillNonExcluded)
            {
                config.KillNonExcluded = false;
                SaveConfigQuietly();
                ShowToast("已关闭清理时结束未排除程序", false);
                Invalidate();
                return;
            }

            DialogResult dr = MessageBox.Show(this,
                "开启后，手动和后台自动清理都会结束未加入排除名单的普通程序，未保存的工作可能丢失。\n\n" +
                "系统程序、安全软件、关键进程和本工具自身始终受到保护。\n\n确定开启吗？",
                "结束未排除程序", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (dr != DialogResult.Yes) return;

            config.KillNonExcluded = true;
            SaveConfigQuietly();
            ShowToast("已开启清理时结束未排除程序，系统与安全软件始终受到保护", false);
            Invalidate();
        }

        private void DrawSoftPrimaryButton(Graphics g, RectangleF rectLogical, string text, string hitId)
        {
            RectangleF r = new RectangleF(rectLogical.X * scale, rectLogical.Y * scale, rectLogical.Width * scale, rectLogical.Height * scale);
            bool hover = IsHover(hitId);
            bool pressed = IsPressed(hitId);
            Color fill = pressed ? UiTheme.AccentPressed : (hover ? UiTheme.Accent : UiTheme.AccentSoft);
            Color border = hover || pressed ? fill : Color.FromArgb(198, 233, 223);
            Color fg = hover || pressed ? Color.White : UiTheme.AccentDark;
            UiTheme.FillRound(g, r, S(10), fill);
            UiTheme.StrokeRound(g, r, S(10), border, Math.Max(1f, S(1)));
            UiTheme.Text(g, text, UiTheme.Font(8.8f, FontStyle.Bold), fg, r, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void ToggleStartup()
        {
            bool target = !startupEnabled;
            try
            {
                bool usingTask = false;
                string message;
                if (target)
                {
                    bool preferElevated = config.DeepPrerequisites && isAdmin;
                    bool ok = StartupManager.SetEnabled(true, preferElevated, out usingTask);
                    startupEnabled = StartupManager.IsEnabled();
                    if (!ok || !startupEnabled)
                    {
                        ShowToast("开机启动设置未生效，系统限制了本次写入，请稍后重试", true);
                        Invalidate();
                        return;
                    }
                    if (preferElevated && usingTask)
                        message = "已开启开机自动启动，登录后将以高权限在托盘静默运行";
                    else if (preferElevated)
                        message = "已开启开机自动启动，但高权限任务未能创建，已保留普通启动";
                    else
                        message = "已开启开机自动启动，登录后将在托盘静默运行";
                }
                else
                {
                    bool ok = StartupManager.SetEnabled(false, false, out usingTask);
                    startupEnabled = StartupManager.IsEnabled();
                    if (!ok || startupEnabled)
                    {
                        startupEnabled = StartupManager.IsEnabled();
                        ShowToast("开机启动设置未生效，系统限制了本次写入，请稍后重试", true);
                        Invalidate();
                        return;
                    }
                    message = "已关闭开机自动启动";
                }
                ShowToast(message, target && config.DeepPrerequisites && isAdmin && !usingTask);
            }
            catch
            {
                startupEnabled = StartupManager.IsEnabled();
                ShowToast("开机启动设置未生效，系统限制了本次写入，请稍后重试", true);
            }
            Invalidate();
        }

        private bool VerifyDeepClean(out string failure)
        {
            int status;
            if (Cleaner.TryPrepareDeepPrerequisites(out status))
            {
                failure = "";
                return true;
            }
            failure = Cleaner.DescribeDeepFailure(status);
            return false;
        }

        private bool StartElevatedProcess(string extraArgs, out bool cancelled)
        {
            cancelled = false;
            try
            {
                ConfigStore.Save(config);
                string exe = Assembly.GetExecutingAssembly().Location;
                string arguments = "--elevated" + (string.IsNullOrEmpty(extraArgs) ? "" : " " + extraArgs);
                ProcessStartInfo psi = new ProcessStartInfo(exe, arguments);
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                Process.Start(psi);
                return true;
            }
            catch (Win32Exception ex)
            {
                cancelled = ex.NativeErrorCode == 1223;
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void ExitForElevation()
        {
            exitingForElevation = true;
            allowExit = true;
            DisposeTray();
            Close();
        }

        private void Elevate()
        {
            if (isAdmin) return;
            bool cancelled;
            if (StartElevatedProcess("", out cancelled))
            {
                ExitForElevation();
                return;
            }
            ShowToast(cancelled ? "已取消管理员授权，当前仍为标准权限" : "切换管理员权限没有完成，请稍后重试", !cancelled);
        }

        /// <summary>
        /// If autostart is on, upgrades it to the high-privilege logon task required
        /// by deep clean. Returns an extra note for the toast; warning reports whether
        /// that note describes a problem.
        /// </summary>
        private string TryUpgradeStartupForPrerequisites(out bool warning)
        {
            warning = false;
            if (!startupEnabled) return "";
            try
            {
                if (StartupManager.IsElevatedTaskEnabled()) return "";
                bool usingTask;
                bool ok = StartupManager.SetEnabled(true, true, out usingTask);
                startupEnabled = StartupManager.IsEnabled();
                if (!ok || !usingTask)
                {
                    warning = true;
                    if (startupEnabled)
                        return "；高权限开机启动未能设置，已保留普通启动方式";
                    return "；高权限开机启动未能设置，请在设置中重新开启开机自启";
                }
                return "；开机自启已切换为高权限后台运行";
            }
            catch
            {
                startupEnabled = StartupManager.IsEnabled();
                warning = true;
                return "；高权限开机启动未能设置，请在设置中重新开启开机自启";
            }
        }

        /// <summary>Restores a normal-privilege Run key when deep clean is turned off.</summary>
        private string DowngradeStartupForStandardClean()
        {
            if (!startupEnabled) return "";
            try
            {
                bool usingTask;
                bool ok = StartupManager.SetEnabled(true, false, out usingTask);
                startupEnabled = StartupManager.IsEnabled();
                if (!ok || usingTask || !startupEnabled)
                {
                    return "；开机自启未能恢复为普通模式，请在设置中重新开启";
                }
                return "；开机自启已恢复为普通模式";
            }
            catch
            {
                startupEnabled = StartupManager.IsEnabled();
                return "；开机自启未能恢复为普通模式，请在设置中重新开启";
            }
        }

        /// <summary>
        /// Enforces the rule that deep cleaning and its prerequisites are only kept
        /// ON when they have actually been verified. Runs before the first paint / auto clean.
        /// </summary>
        private void InitializeDeepCleanPolicy()
        {
            deepPolicyMessage = "";
            deepPolicyError = false;

            if (pendingPrepareDeep || pendingEnableDeep)
            {
                if (!isAdmin)
                {
                    config.DeepPrerequisites = false;
                    config.DeepClean = false;
                    ConfigStore.Save(config);
                    deepPolicyMessage = pendingPrepareDeep
                        ? "未获得管理员权限，深度清理前提未配置"
                        : "未获得管理员权限，深度清理保持关闭";
                    deepPolicyError = true;
                    return;
                }

                string failure;
                if (VerifyDeepClean(out failure))
                {
                    bool explicitEnable = pendingEnableDeep || config.DeepClean;
                    config.DeepPrerequisites = true;
                    config.DeepClean = explicitEnable;
                    ConfigStore.Save(config);
                    bool startupWarn = false;
                    string startupNote = (pendingPrepareDeep || pendingEnableDeep)
                        ? TryUpgradeStartupForPrerequisites(out startupWarn)
                        : "";
                    if (pendingPrepareDeep)
                        deepPolicyMessage = (explicitEnable
                            ? "深度清理前提已配置，深度清理已开启并验证生效"
                            : "深度清理前提已配置完成，现在可以开启深度清理") + startupNote;
                    else
                        deepPolicyMessage = "深度清理已开启并验证生效" + startupNote;
                    deepPolicyError = startupWarn;
                }
                else
                {
                    config.DeepPrerequisites = false;
                    config.DeepClean = false;
                    ConfigStore.Save(config);
                    deepPolicyMessage = (pendingPrepareDeep
                        ? "深度清理前提配置未完成："
                        : "深度清理未生效，已保持关闭：") + failure;
                    deepPolicyError = true;
                }
                return;
            }

            if (!config.DeepPrerequisites && !config.DeepClean) return;

            if (!isAdmin)
            {
                if (!elevationAttempted)
                {
                    string args = config.DeepClean ? "--enable-deep" : "--prepare-deep";
                    if (startMinimized) args = "--minimized " + args;
                    bool cancelled;
                    if (StartElevatedProcess(args, out cancelled))
                    {
                        ExitForElevation();
                        return;
                    }
                }
                config.DeepPrerequisites = false;
                config.DeepClean = false;
                ConfigStore.Save(config);
                deepPolicyMessage = "深度清理前提需要管理员权限，已关闭深度清理与前提";
                deepPolicyError = true;
                return;
            }

            string fail;
            if (!VerifyDeepClean(out fail))
            {
                config.DeepPrerequisites = false;
                config.DeepClean = false;
                ConfigStore.Save(config);
                deepPolicyMessage = "深度清理前提验证未通过，已关闭深度清理与前提：" + fail;
                deepPolicyError = true;
                return;
            }
            if (config.DeepClean && !config.DeepPrerequisites)
            {
                config.DeepPrerequisites = true;
                ConfigStore.Save(config);
            }
        }

        private void ToggleDeepClean()
        {
            if (config.DeepClean)
            {
                config.DeepClean = false;
                ConfigStore.Save(config);
                ShowToast(config.DeepPrerequisites ? "已切换为标准清理，深度清理前提保持就绪" : "已切换为标准清理", false);
                Invalidate();
                return;
            }

            if (!isAdmin)
            {
                bool cancelled;
                if (StartElevatedProcess("--enable-deep", out cancelled))
                {
                    ExitForElevation();
                }
                else
                {
                    config.DeepClean = false;
                    ConfigStore.Save(config);
                    ShowToast(cancelled ? "已取消管理员授权，深度清理保持关闭" : "管理员授权请求没有完成，深度清理保持关闭", !cancelled);
                    Invalidate();
                }
                return;
            }

            string failure;
            if (VerifyDeepClean(out failure))
            {
                config.DeepPrerequisites = true;
                config.DeepClean = true;
                ConfigStore.Save(config);
                bool startupWarn;
                string startupNote = TryUpgradeStartupForPrerequisites(out startupWarn);
                ShowToast("深度清理已开启并验证生效" + startupNote, startupWarn);
                Invalidate();
            }
            else
            {
                config.DeepClean = false;
                config.DeepPrerequisites = false;
                ConfigStore.Save(config);
                Cleaner.RevokeDeepPrivilege();
                string startupNote = DowngradeStartupForStandardClean();
                ShowToast("深度清理未生效，已保持关闭：" + failure + startupNote, true);
                Invalidate();
            }
        }

        private void ToggleDeepPrerequisites()
        {
            if (config.DeepPrerequisites && isAdmin)
            {
                bool deepWasOn = config.DeepClean;
                config.DeepPrerequisites = false;
                config.DeepClean = false;
                ConfigStore.Save(config);
                Cleaner.RevokeDeepPrivilege();
                string startupNote = DowngradeStartupForStandardClean();
                ShowToast((deepWasOn ? "已关闭深度清理前提，深度清理也已关闭" : "已关闭深度清理前提") + startupNote,
                    startupNote.Length > 0);
                Invalidate();
                return;
            }

            if (!isAdmin)
            {
                bool cancelled;
                if (StartElevatedProcess("--prepare-deep", out cancelled))
                {
                    ExitForElevation();
                }
                else
                {
                    config.DeepPrerequisites = false;
                    ConfigStore.Save(config);
                    ShowToast(cancelled ? "已取消管理员授权，深度清理前提保持关闭" : "管理员授权请求没有完成，深度清理前提保持关闭", !cancelled);
                    Invalidate();
                }
                return;
            }

            string failure;
            if (VerifyDeepClean(out failure))
            {
                bool deepWasOn = config.DeepClean;
                config.DeepPrerequisites = true;
                ConfigStore.Save(config);
                bool startupWarn;
                string startupNote = TryUpgradeStartupForPrerequisites(out startupWarn);
                ShowToast((deepWasOn
                        ? "深度清理前提已配置完成，深度清理保持开启"
                        : "深度清理前提已配置完成，现在可以打开深度清理") + startupNote,
                    startupWarn);
                Invalidate();
            }
            else
            {
                config.DeepPrerequisites = false;
                config.DeepClean = false;
                ConfigStore.Save(config);
                Cleaner.RevokeDeepPrivilege();
                string startupNote = DowngradeStartupForStandardClean();
                ShowToast("深度清理前提配置未完成：" + failure + startupNote, true);
                Invalidate();
            }
        }

        private void OpenDataFolder()
        {
            string error;
            if (ConfigStore.TryOpenConfigFolder(out error)) return;

            bool copied = false;
            try
            {
                Clipboard.SetText(ConfigStore.ConfigDirectory);
                copied = true;
            }
            catch { }

            ShowToast(copied
                    ? "打开数据目录失败，路径已复制，请粘贴到资源管理器打开"
                    : "打开数据目录失败，请在资源管理器中手动打开：" + ConfigStore.ConfigDirectory,
                true);
            Invalidate();
        }

        private void ResetSettings()
        {
            DialogResult dr = MessageBox.Show(this,
                "将恢复默认设置（保留排除名单和历史记录），并关闭深度清理、其前提、结束未排除程序开关与开机自动启动。\n\n继续吗？",
                "恢复默认设置", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (dr != DialogResult.Yes) return;

            config.AutoClean = true;
            config.IntervalMinutes = 15;
            config.DeepClean = false;
            config.DeepPrerequisites = false;
            config.KillNonExcluded = false;
            config.MinimizeToTray = true;
            config.NotifyOnClean = true;
            nextAutoLocal = DateTime.Now.AddMinutes(config.IntervalMinutes);
            try
            {
                bool usingTask;
                StartupManager.SetEnabled(false, false, out usingTask);
            }
            catch { }
            startupEnabled = StartupManager.IsEnabled();
            Cleaner.RevokeDeepPrivilege();
            ConfigStore.Save(config);
            UpdateTrayState();
            ShowToast("已恢复默认设置，排除名单已保留", false);
            Invalidate();
        }
    }
}
