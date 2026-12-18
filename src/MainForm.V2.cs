using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace QingFengMem
{
    internal sealed partial class MainForm
    {
        private Image backgroundImage;
        private int settingsTab = 0;
        private bool updateChecking = false;
#if EDITION_FULL
        private UpdateCheckResult lastUpdate = null;
#endif
        private string updateStatus = "";
        private bool statsLoading = false;
#if EDITION_FULL
        private DownloadStatsResult lastStats = null;
#endif
        private string statsStatus = "";

        private void ApplyAppearance()
        {
            if (backgroundImage != null)
            {
                try { backgroundImage.Dispose(); } catch { }
                backgroundImage = null;
            }
            bool hasBackground = false;
            if (EditionInfo.IsFull && !string.IsNullOrEmpty(config.BackgroundImage) && File.Exists(config.BackgroundImage))
            {
                try
                {
                    using (FileStream fs = new FileStream(config.BackgroundImage, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Image img = Image.FromStream(fs))
                    {
                        backgroundImage = new Bitmap(img);
                        hasBackground = true;
                    }
                }
                catch { backgroundImage = null; }
            }
            string style = (EditionInfo.IsFull && config.EndfieldUnlocked) ? ThemeManager.NormalizeStyle(config.UiStyle) : "classic";
            if (string.Equals(style, ThemeManager.HiddenStyle, StringComparison.OrdinalIgnoreCase))
            {
                // Endfield appearance is always the dark industrial yellow/black palette.
                ThemeManager.Apply("graphite", "", false, ThemeManager.HiddenStyle, "dark");
            }
            else if (EditionInfo.IsFull)
            {
                ThemeManager.Apply(config.ThemePreset, config.AccentColor, hasBackground, style, config.AppearanceMode);
            }
            else
            {
                ThemeManager.Apply("teal", "", false, "classic", "light");
            }
            BackColor = UiTheme.Background;
            ApplyOpacity();
            ApplyEndfieldChrome();
            Invalidate();
        }

        private void ApplyOpacity()
        {
            if (!EditionInfo.IsFull) return;
            // v2.3: the whole window stays fully opaque; only card backgrounds
            // become translucent so text and controls remain crisp.
            try { Opacity = 1.0; } catch { }
            int pct = AppConfig.ClampOpacity(config.WindowOpacity);
            float alpha = 0.35f + (pct / 100f) * 0.65f;
            if (alpha < 0.35f) alpha = 0.35f;
            if (alpha > 1.0f) alpha = 1.0f;
            UiTheme.SetCardAlpha(alpha);
        }

        private void SetWindowOpacity(int percent)
        {
            if (!EditionInfo.IsFull) return;
            config.WindowOpacity = AppConfig.ClampOpacity(percent);
            SaveConfigQuietly();
            ApplyOpacity();
            Invalidate(true);
        }

        private void UnlockEndfield()
        {
            if (!EditionInfo.IsFull) return;
            config.EndfieldUnlocked = true;
            config.UiStyle = ThemeManager.HiddenStyle;
            SaveConfigQuietly();
            ApplyAppearance();
            ShowToast(Loc.T("已解锁终末地界面风格", "Endfield UI style unlocked"), false);
        }

        private void PaintContentBackground(Graphics g)
        {
            // OnPaint applies ScaleTransform(viewFitX, viewFitY) before calling this
            // method, so every coordinate here MUST be in design space (logical *
            // scale), like S()/R() elsewhere. Using ClientSize (physical pixels)
            // made the background image, its clip and the tint drift away from the
            // rest of the UI as soon as the window was resized.
            RectangleF content = UiTheme.DesignContentRect(scale);
            if (content.Width <= 0 || content.Height <= 0) return;
            if (backgroundImage != null)
            {
                RectangleF dest = UiTheme.CoverRect(content, backgroundImage.Width, backgroundImage.Height);
                GraphicsState state = g.Save();
                g.SetClip(content);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(backgroundImage, dest);
                g.Restore(state);
                using (SolidBrush tint = new SolidBrush(Color.FromArgb(UiTheme.IsDark ? 110 : 70, UiTheme.Background)))
                    g.FillRectangle(tint, content);
            }
            if (EditionInfo.IsFull)
                UiTheme.DrawBackdrop(g, content, scale);
        }

        private void SelectThemePreset(string preset)
        {
            if (!EditionInfo.IsFull) return;
            config.ThemePreset = ThemeManager.NormalizePreset(preset);
            config.AccentColor = "";
            SaveConfigQuietly();
            ApplyAppearance();
        }

        private void SelectAccent(string hex)
        {
            if (!EditionInfo.IsFull) return;
            config.AccentColor = ThemeManager.NormalizeAccent(hex);
            SaveConfigQuietly();
            ApplyAppearance();
        }

        private void SelectUiStyle(string style)
        {
            if (!EditionInfo.IsFull) return;
            string norm = ThemeManager.NormalizeStyle(style);
            if (string.Equals(norm, ThemeManager.HiddenStyle, StringComparison.OrdinalIgnoreCase) && !config.EndfieldUnlocked) return;
            config.UiStyle = norm;
            SaveConfigQuietly();
            ApplyAppearance();
        }

        private void SelectAppearanceMode(string mode)
        {
            if (!EditionInfo.IsFull) return;
            config.AppearanceMode = ThemeManager.NormalizeAppearance(mode);
            SaveConfigQuietly();
            ApplyAppearance();
        }

        private void ChooseBackground()
        {
            if (!EditionInfo.IsFull) return;
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = Loc.T("选择背景图片", "Choose a background image");
                dlg.Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp";
                dlg.CheckFileExists = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    FileInfo fi = new FileInfo(dlg.FileName);
                    if (fi.Length > 20L * 1024L * 1024L)
                    {
                        ShowToast(Loc.T("图片过大（请选择 20 MB 以内的图片）", "Image is too large (20 MB maximum)"), true);
                        return;
                    }
                    using (Image probe = Image.FromFile(dlg.FileName))
                    {
                        if (probe.Width < 16 || probe.Height < 16) throw new InvalidOperationException("image_too_small");
                    }
                    string dir = ConfigStore.ConfigDirectory;
                    Directory.CreateDirectory(dir);
                    string ext = (Path.GetExtension(dlg.FileName) ?? ".png").ToLowerInvariant();
                    if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".bmp") ext = ".png";
                    string dest = Path.Combine(dir, "background" + ext);
                    File.Copy(dlg.FileName, dest, true);
                    string old = config.BackgroundImage;
                    config.BackgroundImage = dest;
                    SaveConfigQuietly();
                    if (!string.IsNullOrEmpty(old) && !string.Equals(old, dest, StringComparison.OrdinalIgnoreCase) &&
                        old.StartsWith(dir, StringComparison.OrdinalIgnoreCase) && Path.GetFileName(old).StartsWith("background", StringComparison.OrdinalIgnoreCase))
                    {
                        try { File.Delete(old); } catch { }
                    }
                    ApplyAppearance();
                    ShowToast(Loc.T("背景图片已更新", "Background image updated"), false);
                }
                catch
                {
                    ShowToast(Loc.T("背景图片设置失败，请确认图片格式", "Could not set the background image; check the file format"), true);
                }
            }
        }

        private void ClearBackground()
        {
            if (!EditionInfo.IsFull) return;
            string old = config.BackgroundImage;
            config.BackgroundImage = "";
            SaveConfigQuietly();
            if (!string.IsNullOrEmpty(old) && File.Exists(old))
            {
                try { File.Delete(old); } catch { }
            }
            ApplyAppearance();
            ShowToast(Loc.T("已恢复纯色背景", "Background image removed"), false);
        }

        private void ToggleAutoUpdate()
        {
            if (!EditionInfo.IsFull) return;
            config.AutoUpdateCheck = !config.AutoUpdateCheck;
            SaveConfigQuietly();
            ShowToast(config.AutoUpdateCheck
                ? Loc.T("启动时将自动检查更新", "Updates will be checked on launch")
                : Loc.T("已关闭启动时自动检查更新", "Automatic update checks on launch are off"), false);
            Invalidate();
        }

#if EDITION_FULL
        private void BeginUpdateCheck(bool automatic)
        {
            if (!EditionInfo.IsFull) return;
            if (updateChecking)
            {
                if (!automatic) ShowToast(Loc.T("正在检查更新，请稍候", "Checking for updates, please wait"), false);
                return;
            }
            updateChecking = true;
            if (!automatic) updateStatus = Loc.T("正在检查更新...", "Checking for updates...");
            if (page == 2 && settingsTab == 2) Invalidate();
            ThreadPool.QueueUserWorkItem(delegate
            {
                UpdateCheckResult r = UpdateService.CheckForUpdate(EditionInfo.Version);
                try
                {
                    if (!IsDisposed && IsHandleCreated)
                        BeginInvoke(new Action(delegate { OnUpdateChecked(r, automatic); }));
                }
                catch { }
            });
        }

        private string FriendlyUpdateError(string error)
        {
            if (error == "not_configured") return Loc.T("未配置更新源", "Update source is not configured");
            if (error == "invalid_feed") return Loc.T("更新源返回的数据格式无效", "The update feed returned an invalid format");
            if (error == "invalid_url") return Loc.T("更新源地址无效", "The update URL is invalid");
            return error;
        }

        /// <summary>v2.3: rebuild the localized update status from a cached result,
        /// so switching language refreshes the Update page instead of showing stale text.</summary>
        private string DescribeUpdateResult(UpdateCheckResult r)
        {
            if (r == null) return "";
            if (!r.Configured)
                return Loc.T("未配置更新源，请联系发布者", "Update source is not configured");
            if (!r.Success)
                return Loc.T("检查更新失败：", "Update check failed: ") + FriendlyUpdateError(r.Error);
            if (r.Available)
                return Loc.F("发现新版本 v{0}", "New version v{0} is available", r.LatestVersion);
            return Loc.F("当前已是最新版本（v{0}）", "You are on the latest version (v{0})", EditionInfo.Version);
        }

        /// <summary>v2.3: rebuild the localized download-stat status from a cached result.</summary>
        private string DescribeStatsResult(DownloadStatsResult r)
        {
            if (r == null) return "";
            if (!r.Configured) return Loc.T("统计源未配置", "Statistics source is not configured");
            if (!r.Success) return Loc.T("读取失败：", "Load failed: ") + r.Error;
            return "";
        }

        private void OnUpdateChecked(UpdateCheckResult r, bool automatic)
        {
            updateChecking = false;
            lastUpdate = r;
            updateStatus = DescribeUpdateResult(r);

            if (automatic)
            {
                if (r.Success && r.Available)
                    ShowToast(Loc.F("发现新版本 v{0}，可在设置中查看", "New version v{0} available — see Settings", r.LatestVersion), false);
            }
            else
            {
                string title = Loc.T("检查更新", "Check for updates");
                if (r.Success && r.Available)
                {
                    string body = Loc.F("发现新版本 v{0}（当前 v{1}）。", "New version v{0} is available (current v{1}).", r.LatestVersion, EditionInfo.Version);
                    if (!string.IsNullOrEmpty(r.Notes)) body += "\n\n" + (r.Notes.Length > 600 ? r.Notes.Substring(0, 600) + "..." : r.Notes);
                    body += "\n\n" + Loc.T("是否打开下载页面？", "Open the download page now?");
                    if (MessageBox.Show(this, body, title, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        OpenUpdatePage();
                }
                else if (r.Success)
                {
                    MessageBox.Show(this, Loc.F("当前已是最新版本（v{0}）。", "You are on the latest version (v{0}).", EditionInfo.Version),
                        title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, updateStatus, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            if (page == 2 && settingsTab == 2) Invalidate();
        }

        private void OpenUpdatePage()
        {
            string url = "";
            if (lastUpdate != null && !string.IsNullOrEmpty(lastUpdate.DownloadUrl)) url = lastUpdate.DownloadUrl;
            if (string.IsNullOrEmpty(url))
            {
                string repo = EditionInfo.EffectiveRepoName;
                if (repo.Length > 0) url = "https://github.com/" + EditionInfo.GitHubUser + "/" + repo + "/releases/latest";
                else url = "https://github.com/" + EditionInfo.GitHubUser;
            }
            OpenExternalLink(url, Loc.T("更新页面", "update page"));
        }

        private void BeginStatsRefresh()
        {
            if (!EditionInfo.IsFull || statsLoading) return;
            statsLoading = true;
            if (string.IsNullOrEmpty(statsStatus)) statsStatus = Loc.T("正在读取下载量...", "Loading download count...");
            if (page == 2 && settingsTab == 2) Invalidate();
            ThreadPool.QueueUserWorkItem(delegate
            {
                DownloadStatsResult r = UpdateService.FetchDownloadStats();
                try
                {
                    if (!IsDisposed && IsHandleCreated)
                        BeginInvoke(new Action(delegate { OnStatsLoaded(r); }));
                }
                catch { }
            });
        }

        private void OnStatsLoaded(DownloadStatsResult r)
        {
            statsLoading = false;
            lastStats = r;
            statsStatus = DescribeStatsResult(r);
            if (page == 2 && settingsTab == 2) Invalidate();
        }

        /// <summary>v2.3: re-localize cached update/download statuses after a language switch.</summary>
        private void RefreshUpdatePageLanguage()
        {
            if (lastUpdate != null) updateStatus = DescribeUpdateResult(lastUpdate);
            if (lastStats != null) statsStatus = DescribeStatsResult(lastStats);
        }
#endif
    }
}
