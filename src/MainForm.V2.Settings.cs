using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace QingFengMem
{
    internal sealed partial class MainForm
    {
        private static readonly Color[] ThemeSwatches = new Color[]
        {
            Color.FromArgb(14, 164, 127),
            Color.FromArgb(37, 99, 235),
            Color.FromArgb(124, 58, 237),
            Color.FromArgb(234, 88, 12),
            Color.FromArgb(75, 85, 99)
        };

        // Opacity slider geometry (logical pixels).
        private const float OpacityTrackX0 = 380f;
        private const float OpacityTrackX1 = 840f;
        private const float OpacityTrackY = 524f;
        private bool opacityDragging = false;

        private void PaintSettingsTabs(Graphics g)
        {
            DrawV2Tab(g, new RectangleF(631, 42, 92, 32),
                Loc.T("常规", "General"), "set.tab.0", settingsTab == 0);
            DrawV2Tab(g, new RectangleF(728, 42, 92, 32),
                Loc.T("外观", "Appearance"), "set.tab.1", settingsTab == 1);
#if EDITION_FULL
            DrawV2Tab(g, new RectangleF(825, 42, 92, 32),
                Loc.T("更新", "Updates"), "set.tab.2", settingsTab == 2);
#endif
        }

        private void DrawV2Tab(Graphics g, RectangleF logical, string text, string hitId, bool active)
        {
            RectangleF r = R(logical.X, logical.Y, logical.Width, logical.Height);
            bool hover = IsHover(hitId) || IsPressed(hitId);
            Color fill = active ? UiTheme.Accent : (hover ? UiTheme.AccentSoft : UiTheme.SegBg);
            Color fg = active ? UiTheme.OnAccent : UiTheme.TextSecondary;
            if (UiTheme.Endfield)
            {
                using (GraphicsPath chip = UiTheme.ChamferRect(r, S(7)))
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, chip);
            }
            else UiTheme.FillRound(g, r, S(12), fill);
            UiTheme.Text(g, text, UiTheme.Font(8.2f, FontStyle.Bold), fg, r,
                UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void PaintV2Settings(Graphics g)
        {
#if EDITION_FULL
            if (settingsTab == 2)
                PaintUpdateSettings(g);
            else
#endif
                PaintAppearanceSettings(g);
        }

        private void PaintAppearanceSettings(Graphics g)
        {
            bool en = Loc.IsEnglish;

            RectangleF cardA = R(224, 108, 708, 176);
            UiTheme.DrawCard(g, cardA, S(18), scale);
            UiTheme.Text(g, Loc.T("界面风格与昼夜模式", "Style & Day/Night Mode"), UiTheme.Font(10.5f, FontStyle.Bold),
                UiTheme.Ink, R(248, 120, 460, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            if (config.EndfieldUnlocked)
            {
                bool efActive = string.Equals(ThemeManager.NormalizeStyle(config.UiStyle), ThemeManager.HiddenStyle, StringComparison.OrdinalIgnoreCase);
                RectangleF chip = R(778, 118, 132, 26);
                bool hover = IsHover("set.style.endfield") || IsPressed("set.style.endfield");
                Color fill = efActive ? UiTheme.Accent : (hover ? UiTheme.RowHover : UiTheme.InputBg);
                Color fg = efActive ? UiTheme.OnAccent : UiTheme.AccentDark;
                if (UiTheme.Endfield)
                {
                    using (GraphicsPath cp = UiTheme.ChamferRect(chip, S(5)))
                    using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, cp);
                    UiTheme.StrokeRound(g, chip, S(5), UiTheme.Accent, Math.Max(1f, S(1)));
                }
                else
                {
                    UiTheme.FillRound(g, chip, S(9), fill);
                    UiTheme.StrokeRound(g, chip, S(9), UiTheme.Accent, Math.Max(1f, S(1)));
                }
                UiTheme.Text(g, "◆ " + Loc.T("终末地风格", "Endfield"), UiTheme.Font(8.1f, FontStyle.Bold), fg, chip,
                    UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }

            UiTheme.Text(g, Loc.T("界面风格", "Interface style"), UiTheme.Font(8.6f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 146, 300, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            for (int i = 0; i < ThemeManager.Styles.Length; i++)
                DrawStyleCard(g, ThemeManager.Styles[i], i);

            UiTheme.Text(g, Loc.T("昼夜模式", "Day / night"), UiTheme.Font(8.6f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 224, 100, 26), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            for (int i = 0; i < ThemeManager.Appearances.Length; i++)
            {
                string key = ThemeManager.Appearances[i];
                string hitId = "set.appearance." + key;
                RectangleF lr = new RectangleF(352f + i * 114f, 217f, 108f, 30f);
                RectangleF r = R(lr.X, lr.Y, lr.Width, lr.Height);
                bool active = string.Equals(ThemeManager.NormalizeAppearance(config.AppearanceMode), key, StringComparison.OrdinalIgnoreCase);
                bool hover = IsHover(hitId) || IsPressed(hitId);
                Color fill = active ? UiTheme.Accent : (hover ? UiTheme.AccentSoft : UiTheme.SegBg);
                Color fg = active ? UiTheme.OnAccent : UiTheme.TextSecondary;
                if (UiTheme.Endfield)
                {
                    using (GraphicsPath chip = UiTheme.ChamferRect(r, S(6)))
                    using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, chip);
                }
                else UiTheme.FillRound(g, r, S(10), fill);
                UiTheme.Text(g, ThemeManager.AppearanceLabel(key, en), UiTheme.Font(8.3f, FontStyle.Bold), fg, r,
                    UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
            UiTheme.Text(g, Loc.T("跟随系统：随 Windows 的应用深浅色设置自动切换白天 / 夜晚。",
                    "Auto follows the Windows app light/dark setting for day or night."),
                UiTheme.Font(7.8f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 256, 660, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            RectangleF cardB = R(224, 296, 708, 290);
            UiTheme.DrawCard(g, cardB, S(18), scale);
            UiTheme.Text(g, Loc.T("主题配色与背景", "Theme & Background"), UiTheme.Font(10.5f, FontStyle.Bold),
                UiTheme.Ink, R(248, 304, 420, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            for (int i = 0; i < ThemeManager.Presets.Length; i++)
                DrawThemePreset(g, ThemeManager.Presets[i], i);

            UiTheme.Text(g, Loc.T("强调色", "Accent color"), UiTheme.Font(8.6f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 372, 200, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            string currentAccent = ThemeManager.NormalizeAccent(config.AccentColor);
            bool hasCustomAccent = currentAccent.Length > 0;
            for (int i = 0; i < ThemeManager.Accents.Length; i++)
            {
                string hex = ThemeManager.Accents[i];
                Color c;
                if (!ThemeManager.TryParseHex(hex, out c)) c = UiTheme.Accent;
                float cx = 261f + i * 46f;
                float cy = 402f;
                string hitId = "set.accent." + i;
                bool hover = IsHover(hitId) || IsPressed(hitId);
                bool selected = hasCustomAccent && string.Equals(ThemeManager.NormalizeAccent(hex), currentAccent, StringComparison.OrdinalIgnoreCase);
                RectangleF ring = R(cx - 15f, cy - 15f, 30f, 30f);
                if (selected)
                    UiTheme.FillRound(g, ring, S(15), UiTheme.AccentSoft);
                using (SolidBrush b = new SolidBrush(c))
                    g.FillEllipse(b, R(cx - 9f, cy - 9f, 18f, 18f));
                if (hover)
                {
                    using (Pen p = new Pen(Color.FromArgb(120, UiTheme.Ink), Math.Max(1f, S(1.4f))))
                        g.DrawEllipse(p, R(cx - 11f, cy - 11f, 22f, 22f));
                }
                if (selected)
                {
                    using (Pen p = new Pen(UiTheme.AccentDark, Math.Max(1.5f, S(1.8f))))
                        g.DrawEllipse(p, R(cx - 12f, cy - 12f, 24f, 24f));
                }
            }

            UiTheme.Text(g, Loc.T("背景图片", "Background image"), UiTheme.Font(8.6f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 422, 200, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            string bgName = Loc.T("默认渐变", "Default gradient");
            if (backgroundImage != null && !string.IsNullOrEmpty(config.BackgroundImage))
            {
                try { bgName = Path.GetFileName(config.BackgroundImage); } catch { }
            }
            UiTheme.Text(g, bgName, UiTheme.Font(8.1f, FontStyle.Regular), UiTheme.TextMuted,
                R(390, 422, 520, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            DrawOutlineButton(g, new RectangleF(248, 444, 150, 32),
                Loc.T("选择图片…", "Choose image..."), "set.bg.choose",
                UiTheme.AccentDark, UiTheme.Accent, UiTheme.AccentSoft);
            bool hasBg = backgroundImage != null && !string.IsNullOrEmpty(config.BackgroundImage);
            DrawOutlineButton(g, new RectangleF(408, 444, 110, 32),
                Loc.T("清除背景", "Clear"), "set.bg.clear",
                hasBg ? UiTheme.TextSecondary : UiTheme.TextMuted,
                hasBg ? UiTheme.InputBorder : UiTheme.Divider,
                UiTheme.RowHover);

            UiTheme.Text(g, Loc.T("支持 PNG / JPG / BMP，最大 20 MB；背景图片会叠加在所选主题之上。",
                    "Supports PNG / JPG / BMP up to 20 MB; the image is layered under the selected theme."),
                UiTheme.Font(7.8f, FontStyle.Regular), UiTheme.TextMuted,
                R(530, 452, 380, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
                g.DrawLine(divider, S(248), S(488), S(908), S(488));

            // Card-background opacity slider (0% - 100%). v2.3: affects card fills only.
            int pct = AppConfig.ClampOpacity(config.WindowOpacity);
            UiTheme.Text(g, Loc.T("卡片背景透明度", "Card opacity"), UiTheme.Font(8.6f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 498, 120, 24), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            float trackX0 = OpacityTrackX0, trackX1 = OpacityTrackX1, trackY = OpacityTrackY;
            float ratio = pct / 100f;
            float knobX = trackX0 + (trackX1 - trackX0) * ratio;
            RectangleF track = new RectangleF(S(trackX0), S(trackY - 3f), S(trackX1 - trackX0), S(6f));
            bool sliderHover = IsHover("set.opacity.track") || opacityDragging;
            UiTheme.FillRound(g, track, S(3f), UiTheme.Track);
            if (pct > 0)
                UiTheme.FillRound(g, new RectangleF(S(trackX0), S(trackY - 3f), S(knobX - trackX0), S(6f)), S(3f), UiTheme.Accent);
            else
                UiTheme.FillRound(g, new RectangleF(S(trackX0), S(trackY - 3f), S(6f), S(6f)), S(3f), UiTheme.Accent);
            // Tick marks at 0/25/50/75/100.
            for (int i = 0; i <= 4; i++)
            {
                float tx = trackX0 + (trackX1 - trackX0) * (i / 4f);
                using (SolidBrush tb = new SolidBrush(i * 25 <= pct ? UiTheme.Accent : UiTheme.TextMuted))
                    g.FillEllipse(tb, S(tx - 1.1f), S(trackY + 12f), S(2.2f), S(2.2f));
            }
            // Knob.
            if (sliderHover)
            {
                using (SolidBrush halo = new SolidBrush(Color.FromArgb(40, UiTheme.Accent)))
                    g.FillEllipse(halo, S(knobX - 11f), S(trackY - 11f), S(22f), S(22f));
            }
            using (SolidBrush kb = new SolidBrush(UiTheme.Endfield ? UiTheme.Accent : Color.White))
                g.FillEllipse(kb, S(knobX - 7.5f), S(trackY - 7.5f), S(15f), S(15f));
            using (Pen kp = new Pen(UiTheme.Endfield ? UiTheme.OnAccent : UiTheme.Accent, Math.Max(1.6f, S(2f))))
                g.DrawEllipse(kp, S(knobX - 7.5f), S(trackY - 7.5f), S(15f), S(15f));
            if (UiTheme.Endfield)
            {
                using (SolidBrush dot = new SolidBrush(UiTheme.OnAccent))
                    g.FillEllipse(dot, S(knobX - 2.2f), S(trackY - 2.2f), S(4.4f), S(4.4f));
            }
            UiTheme.Text(g, pct + "%", UiTheme.Font(8.8f, FontStyle.Bold), UiTheme.AccentDark,
                R(850, 498, 58, 24), UiTheme.Align.Right, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("只调整卡片背景的透明度，窗口与文字保持清晰；0% 最透、100% 完全不透明，拖动立即生效并自动保存。",
                    "Adjusts card backgrounds only; the window and text stay crisp. 0% is the most transparent, 100% fully opaque; dragging applies instantly and saves."),
                UiTheme.Font(7.6f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 546, 660, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);

            UiTheme.Text(g, Loc.T("所有设置都会立即保存；跟随系统会随 Windows 的深浅色设置自动切换。",
                    "All settings save instantly. Auto mode follows your Windows light/dark setting."),
                UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(224, 598, 708, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

#if EDITION_FULL
        private void PaintUpdateSettings(Graphics g)
        {
            RectangleF cardA = R(224, 108, 708, 292);
            UiTheme.DrawCard(g, cardA, S(18), scale);
            UiTheme.Text(g, Loc.T("更新与下载统计", "Updates & Downloads"), UiTheme.Font(10.5f, FontStyle.Bold),
                UiTheme.Ink, R(248, 120, 420, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            bool updateHover = IsHover("set.update.toggle");
            if (updateHover)
                UiTheme.FillRound(g, R(242, 146, 672, 46), S(12), UiTheme.RowHover);
            UiTheme.Text(g, Loc.T("启动时自动检查更新", "Check for updates on launch"), UiTheme.Font(9.0f, FontStyle.Bold),
                UiTheme.Ink, R(252, 150, 560, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("每次打开程序自动检测是否是最新版本；也可随时手动检测。",
                    "Automatically checks for the latest version on every launch; manual checks are also available."),
                UiTheme.Font(7.9f, FontStyle.Regular), UiTheme.TextSecondary,
                R(252, 167, 600, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            DrawToggle(g, 862, 155, config.AutoUpdateCheck, true, updateHover);

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
                g.DrawLine(divider, S(260), S(198), S(908), S(198));

            string status = !string.IsNullOrEmpty(updateStatus)
                ? updateStatus
                : (updateChecking ? Loc.T("正在检查更新...", "Checking for updates...") : Loc.T("尚未检查更新", "Not checked yet"));
            Color statusColor = UiTheme.TextSecondary;
            if (lastUpdate != null && lastUpdate.Success && lastUpdate.Available) statusColor = UiTheme.AccentDark;
            if (lastUpdate != null && lastUpdate.Configured && !lastUpdate.Success) statusColor = UiTheme.Danger;
            UiTheme.Text(g, status, UiTheme.Font(8.2f, FontStyle.Regular), statusColor,
                R(248, 206, 344, 28), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);

            DrawOutlineButton(g, new RectangleF(604, 204, 140, 30),
                Loc.T("打开下载页", "Open page"), "set.update.open",
                UiTheme.TextSecondary, UiTheme.InputBorder, UiTheme.RowHover);
            DrawSoftPrimaryButton(g, new RectangleF(752, 204, 148, 30),
                updateChecking ? Loc.T("检查中...", "Checking...") : Loc.T("立即检查更新", "Check now"), "set.update.check");

            UiTheme.Text(g, Loc.T("应用下载量", "App downloads"), UiTheme.Font(8.8f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 242, 140, 30), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            string countText;
            Color countColor = UiTheme.Ink;
            if (lastStats != null && lastStats.Success && lastStats.Count >= 0)
                countText = lastStats.Count.ToString("N0");
            else if (statsLoading)
            {
                countText = Loc.T("读取中...", "Loading...");
                countColor = UiTheme.TextSecondary;
            }
            else if (!string.IsNullOrEmpty(statsStatus))
            {
                countText = statsStatus;
                countColor = UiTheme.TextMuted;
            }
            else
            {
                countText = Loc.T("统计源未配置", "Statistics source not configured");
                countColor = UiTheme.TextMuted;
            }
            UiTheme.Text(g, countText, UiTheme.Font(9.2f, FontStyle.Bold), countColor,
                R(360, 242, 420, 30), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
            DrawOutlineButton(g, new RectangleF(800, 242, 92, 30),
                statsLoading ? Loc.T("读取中", "Loading") : Loc.T("刷新统计", "Refresh"), "set.stats.refresh",
                UiTheme.TextSecondary, UiTheme.InputBorder, UiTheme.RowHover);

            UiTheme.Text(g, Loc.T("更新检测与下载量读取 GitHub 公开数据；下载量来自公开的发布统计。",
                    "Update checks and download counts use public GitHub release data."),
                UiTheme.Font(7.8f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 280, 660, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
                g.DrawLine(divider, S(248), S(306), S(908), S(306));

            // Second download resource (Lanzou cloud mirror).
            UiTheme.Text(g, Loc.T("第二下载资源（蓝奏云）", "Second download (Lanzou)"), UiTheme.Font(8.8f, FontStyle.Bold),
                UiTheme.TextSecondary, R(248, 316, 170, 30), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            string mirror = EditionInfo.MirrorDownloadUrl;
            string mirrorShort = mirror.Replace("https://", "").Replace("http://", "");
            UiTheme.Text(g, mirrorShort + Loc.T("   密码 ", "   Password ") + EditionInfo.MirrorPassword,
                UiTheme.Font(8.1f, FontStyle.Regular), UiTheme.TextMuted,
                R(420, 316, 350, 30), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
            DrawSoftPrimaryButton(g, new RectangleF(788, 316, 118, 30),
                Loc.T("打开备用下载", "Open backup"), "set.update.mirror");
            UiTheme.Text(g, Loc.T("备用下载页在 GitHub 访问较慢时使用；点击后会同时复制提取密码 808w。",
                    "Use the backup page when GitHub is slow; clicking also copies the access password 808w."),
                UiTheme.Font(7.8f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 352, 660, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            UiTheme.Text(g, Loc.T("所有设置都会立即保存；自动检查更新仅完整版提供。",
                    "All settings save instantly. Automatic update checks are available in the full edition."),
                UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(224, 598, 708, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }
#endif

        private void DrawStyleCard(Graphics g, string key, int index)
        {
            RectangleF lr = new RectangleF(248f + index * 170f, 166f, 158f, 46f);
            RectangleF r = R(lr.X, lr.Y, lr.Width, lr.Height);
            string hitId = "set.style." + key;
            bool hover = IsHover(hitId) || IsPressed(hitId);
            bool selected = string.Equals(ThemeManager.NormalizeStyle(config.UiStyle), key, StringComparison.OrdinalIgnoreCase);
            Color fill = selected ? UiTheme.AccentSoft : (hover ? UiTheme.RowHover : UiTheme.InputBg);
            Color border = selected ? UiTheme.Accent : UiTheme.CardBorder;
            if (UiTheme.Endfield && selected) fill = Color.FromArgb(40, 255, 210, 0);
            UiTheme.FillRound(g, r, S(12), fill);
            UiTheme.StrokeRound(g, r, S(12), border, Math.Max(1f, S(selected ? 1.6f : 1.0f)));

            RectangleF sw = R(lr.X + 12f, lr.Y + 12f, 22f, 22f);
            if (key == "classic")
            {
                UiTheme.FillRound(g, sw, S(6), UiTheme.Accent);
            }
            else if (key == "liquid" || key == "frosted")
            {
                UiTheme.FillRoundGradient(g, sw, S(6), UiTheme.AccentLight, UiTheme.Accent, 45f);
                if (key == "liquid")
                    UiTheme.FillRound(g, new RectangleF(sw.X + 4, sw.Y + 3, sw.Width - 8, 4), S(2), Color.FromArgb(130, 255, 255, 255));
                else
                    UiTheme.FillRound(g, new RectangleF(sw.X + 4, sw.Y + 4, sw.Width - 8, sw.Height - 8), S(3), Color.FromArgb(150, 255, 255, 255));
            }
            else
            {
                UiTheme.FillRound(g, sw, S(6), UiTheme.AccentSoft);
                UiTheme.StrokeRound(g, sw, S(5), UiTheme.Accent, Math.Max(1f, S(1.2f)));
            }

            Color labelColor = selected ? UiTheme.AccentDark : UiTheme.Ink;
            if (selected && UiTheme.Endfield) labelColor = UiTheme.Accent;
            UiTheme.Text(g, ThemeManager.StyleLabel(key, Loc.IsEnglish), UiTheme.Font(8.4f, FontStyle.Bold),
                labelColor, R(lr.X + 42f, lr.Y + 8f, lr.Width - 48f, 30f), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
        }

        private void DrawThemePreset(Graphics g, string key, int index)
        {
            float ly = 322f;
            float lh = 40f;
            RectangleF rl = new RectangleF(248f + index * 132f, ly, 124f, lh);
            RectangleF r = R(rl.X, rl.Y, rl.Width, rl.Height);
            string hitId = "set.theme." + key;
            bool hover = IsHover(hitId) || IsPressed(hitId);
            string current = ThemeManager.NormalizePreset(config.ThemePreset);
            if (!string.IsNullOrEmpty(ThemeManager.NormalizeAccent(config.AccentColor)) && index == 0) current = "";
            bool selected = string.Equals(current, key, StringComparison.OrdinalIgnoreCase);
            Color fill = selected ? UiTheme.AccentSoft : (hover ? UiTheme.RowHover : UiTheme.InputBg);
            Color border = selected ? UiTheme.Accent : UiTheme.CardBorder;
            if (UiTheme.Endfield && selected) fill = Color.FromArgb(40, 255, 210, 0);
            UiTheme.FillRound(g, r, S(12), fill);
            UiTheme.StrokeRound(g, r, S(12), border, Math.Max(1f, S(selected ? 1.6f : 1.0f)));
            Color swatch = ThemeSwatches[Math.Min(index, ThemeSwatches.Length - 1)];
            using (SolidBrush b = new SolidBrush(swatch))
                g.FillEllipse(b, R(rl.X + 12f, rl.Y + 12f, 16f, 16f));
            UiTheme.Text(g, ThemeManager.PresetLabel(key, Loc.IsEnglish), UiTheme.Font(8.4f, FontStyle.Bold),
                selected ? UiTheme.AccentDark : UiTheme.Ink,
                R(rl.X + 34f, rl.Y + 5f, rl.Width - 38f, 30f), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
        }
    }
}
