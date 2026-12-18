using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QingFengMem
{
    internal sealed partial class MainForm
    {
        private void PaintOverview(Graphics g)
        {
            PaintGaugeCard(g);
            PaintLastCleanCard(g);
            PaintAutoCleanCard(g);
            PaintProtectionCard(g);
            PaintOverviewFooter(g);
        }

        private void PaintGaugeCard(Graphics g)
        {
            RectangleF card = R(224, 104, 318, 336);
            UiTheme.DrawCard(g, card, S(18), scale);

            UiTheme.Text(g, Loc.T("物理内存", "Physical Memory"), UiTheme.Font(10.5f, FontStyle.Bold), UiTheme.Ink,
                R(248, 122, 180, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("实时更新", "Live"), UiTheme.Font(8.3f, FontStyle.Regular), UiTheme.TextMuted,
                R(224 + 318 - 24 - 80, 122, 80, 22), UiTheme.Align.Right, UiTheme.VAlign.Middle, false);

            double pct = 0.0;
            ulong used = 0;
            if (memoryAvailable && totalBytes > 0)
            {
                used = totalBytes >= availBytes ? totalBytes - availBytes : 0;
                pct = used * 100.0 / totalBytes;
                if (pct < 0) pct = 0;
                if (pct > 100) pct = 100;
            }

            float cx = S(383);
            float cy = S(278);
            float radius = S(90);
            float thickness = S(15);

            using (Pen track = new Pen(UiTheme.Track, thickness))
            {
                track.StartCap = LineCap.Round;
                track.EndCap = LineCap.Round;
                g.DrawArc(track, cx - radius, cy - radius, radius * 2f, radius * 2f, -90f, 359.9f);
            }
            if (memoryAvailable && pct > 0.05)
            {
                Color c1, c2;
                if (pct >= 85.0)
                {
                    c1 = Color.FromArgb(245, 158, 11);
                    c2 = Color.FromArgb(239, 68, 68);
                }
                else if (UiTheme.Endfield)
                {
                    c1 = Color.FromArgb(255, 228, 92);
                    c2 = Color.FromArgb(255, 204, 0);
                }
                else
                {
                    c1 = Color.FromArgb(45, 212, 191);
                    c2 = Color.FromArgb(14, 164, 127);
                }
                UiTheme.DrawGradientArc(g, cx, cy, radius, thickness, -90f, (float)(pct * 3.6), c1, c2);
            }

            string bigText = memoryAvailable ? Math.Round(pct).ToString("0") + "%" : "--";
            UiTheme.Text(g, bigText, UiTheme.Number(34f, FontStyle.Bold), UiTheme.Ink,
                R(224, 240, 318, 54), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("内存占用", "Memory in use"), UiTheme.Font(8.8f, FontStyle.Regular), UiTheme.TextSecondary,
                R(224, 288, 318, 20), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);

            if (memoryAvailable)
            {
                string legend = Loc.F("已用 {0}   ·   可用 {1}", "Used {0}   ·   Available {1}", FormatUtil.FormatGaugeGb(used), FormatUtil.FormatGaugeGb(availBytes));
                UiTheme.Text(g, legend, UiTheme.Font(8.9f, FontStyle.Regular), UiTheme.TextSecondary,
                    R(236, 382, 294, 20), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
                UiTheme.Text(g, Loc.F("总内存 {0}", "Total {0}", FormatUtil.FormatGaugeGb(totalBytes)), UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                    R(236, 402, 294, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
            else
            {
                UiTheme.Text(g, Loc.T("暂时读取不到内存信息", "Memory info unavailable"), UiTheme.Font(8.9f, FontStyle.Regular), UiTheme.TextSecondary,
                    R(236, 382, 294, 20), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
                UiTheme.Text(g, Loc.T("稍后会自动重试", "Retrying shortly"), UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                    R(236, 402, 294, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
        }

        private void PaintLastCleanCard(Graphics g)
        {
            RectangleF card = R(558, 104, 374, 160);
            UiTheme.DrawCard(g, card, S(18), scale);

            UiTheme.Text(g, Loc.T("上次清理", "Last Clean"), UiTheme.Font(10.5f, FontStyle.Bold), UiTheme.Ink,
                R(582, 122, 160, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            string when = config.HasLastClean ? FormatUtil.FormatWhen(config.LastCleanUtc) : Loc.T("暂无记录", "No record yet");
            UiTheme.Text(g, when, UiTheme.Font(8.5f, FontStyle.Regular), UiTheme.TextMuted,
                R(760, 122, 148, 22), UiTheme.Align.Right, UiTheme.VAlign.Middle, false);

            if (config.HasLastClean)
            {
                UiTheme.Text(g, Loc.T("释放 ", "Freed ") + FormatUtil.FormatBytes(config.LastCleanFreedBytes),
                    UiTheme.Font(23f, FontStyle.Bold), UiTheme.AccentDark,
                    R(582, 144, 300, 42), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
                string details = Loc.F("清理 {0} 个进程  ·  跳过 {1} 个", "Trimmed {0}  ·  Skipped {1}", config.LastCleanProcessed, config.LastCleanSkipped);
                if (config.LastCleanTerminated > 0)
                    details += Loc.F("  ·  结束 {0} 个程序", "  ·  Closed {0} programs", config.LastCleanTerminated);
                UiTheme.Text(g, details, UiTheme.Font(8.4f, FontStyle.Regular), UiTheme.TextSecondary,
                    R(582, 186, 334, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }
            else
            {
                UiTheme.Text(g, Loc.T("尚未清理", "Not cleaned yet"), UiTheme.Font(23f, FontStyle.Bold), UiTheme.Ink,
                    R(582, 144, 300, 42), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
                UiTheme.Text(g, Loc.T("点击右侧按钮，释放空闲内存", "Click the button to free idle memory"), UiTheme.Font(8.6f, FontStyle.Regular), UiTheme.TextSecondary,
                    R(582, 186, 300, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }

            if (config.DeepClean)
            {
                UiTheme.Text(g, Loc.T("深度清理已开启", "Deep clean is on"), UiTheme.Font(8.2f, FontStyle.Bold), UiTheme.AccentDark,
                    R(582, 209, 190, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
                UiTheme.Text(g, config.KillNonExcluded ? Loc.T("同时结束未排除程序", "Also closes non-excluded apps") : Loc.T("同时释放备用内存缓存", "Clears standby cache too"),
                    UiTheme.Font(7.9f, FontStyle.Regular), UiTheme.TextMuted,
                    R(582, 226, 190, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }
            else
            {
                UiTheme.Text(g, config.KillNonExcluded ? Loc.T("结束未排除程序，关键程序受保护", "Closes non-excluded apps safely") : Loc.T("自动跳过活跃与关键进程", "Active and critical apps skipped"),
                    UiTheme.Font(config.KillNonExcluded ? 7.7f : 8.1f, FontStyle.Regular), UiTheme.TextMuted,
                    R(582, 211, 194, 24), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }

            DrawPrimaryButton(g, new RectangleF(782, 214, 126, 36), cleaning ? Loc.T("清理中…", "Cleaning...") : Loc.T("立即清理", "Clean Now"),
                "clean.now", !cleaning, cleaning);
        }

        private void PaintAutoCleanCard(Graphics g)
        {
            RectangleF card = R(558, 280, 374, 160);
            UiTheme.DrawCard(g, card, S(18), scale);

            UiTheme.Text(g, Loc.T("自动清理", "Auto Clean"), UiTheme.Font(10.5f, FontStyle.Bold), UiTheme.Ink,
                R(582, 298, 160, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            DrawToggle(g, 862, 295, config.AutoClean, true, IsHover("auto.toggle"));

            string desc;
            if (cleaning) desc = Loc.T("正在清理后台内存…", "Cleaning background memory...");
            else if (config.AutoClean) desc = Loc.F("每 {0} 分钟自动释放后台内存", "Frees idle memory every {0} min", config.IntervalMinutes);
            else desc = Loc.T("开启后将在后台定时清理内存", "Turn on to clean memory automatically in the background");
            UiTheme.Text(g, desc, UiTheme.Font(8.5f, FontStyle.Regular), cleaning ? UiTheme.AccentDark : UiTheme.TextSecondary,
                R(582, 322, 270, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            // Interval segmented control.
            RectangleF seg = R(582, 350, 326, 34);
            UiTheme.FillRound(g, seg, S(10), UiTheme.SegBg);
            int[] mins = AppConfig.AllowedIntervals;
            float segW = 326f / mins.Length;
            for (int i = 0; i < mins.Length; i++)
            {
                bool selected = config.IntervalMinutes == mins[i];
                string hitId = "int." + mins[i];
                bool hover = IsHover(hitId);
                RectangleF cell = R(582 + i * segW, 350, segW, 34);
                RectangleF inner = new RectangleF(cell.X + S(3), cell.Y + S(3), cell.Width - S(6), cell.Height - S(6));
                if (selected)
                {
                    UiTheme.FillRound(g, inner, S(8), UiTheme.Accent);
                }
                else if (hover)
                {
                    UiTheme.FillRound(g, inner, S(8), UiTheme.SegHover);
                }
                Color tc = selected ? UiTheme.OnAccent : (hover ? UiTheme.Ink : UiTheme.TextSecondary);
                UiTheme.Text(g, Loc.F("{0} 分钟", "{0} min", mins[i]), UiTheme.Font(8.6f, selected ? FontStyle.Bold : FontStyle.Regular), tc,
                    cell, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }

            string nextText;
            if (!config.AutoClean) nextText = Loc.T("自动清理已暂停，打开右上角开关即可启用", "Auto clean is paused. Use the switch above to enable it.");
            else if (cleaning) nextText = Loc.T("正在清理，完成后重新计时", "Cleaning... timer restarts when done");
            else
            {
                int remain = (int)Math.Ceiling((nextAutoLocal - DateTime.Now).TotalMinutes);
                if (remain < 1) remain = 1;
                nextText = Loc.F("下次清理：{0}  ·  约 {1} 分钟后", "Next clean: {0}  ·  in about {1} min", FormatUtil.FormatWhenLocal(nextAutoLocal), remain);
            }
            UiTheme.Text(g, nextText, UiTheme.Font(8.3f, FontStyle.Regular),
                config.AutoClean ? UiTheme.TextSecondary : UiTheme.TextMuted,
                R(582, 396, 326, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
        }

        private void PaintProtectionCard(Graphics g)
        {
            RectangleF card = R(224, 456, 708, 128);
            UiTheme.DrawCard(g, card, S(18), scale);

            UiTheme.Text(g, Loc.T("自动保护", "Automatic Protection"), UiTheme.Font(10.5f, FontStyle.Bold), UiTheme.Ink,
                R(248, 470, 220, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            // "管理名单" link pill.
            RectangleF link = R(824, 466, 84, 28);
            if (IsHover("manage.exclusions") || IsPressed("manage.exclusions"))
                UiTheme.FillRound(g, link, S(14), UiTheme.AccentSoft);
            UiTheme.Text(g, Loc.T("管理名单", "Manage"), UiTheme.Font(8.6f, FontStyle.Bold), UiTheme.AccentDark,
                R(834, 466, 52, 28), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            Icons.ArrowRight(g, R(884, 473, 14, 14), UiTheme.AccentDark);

            using (Pen divider = new Pen(UiTheme.Divider, Math.Max(1f, S(1))))
            {
                g.DrawLine(divider, S(470), S(512), S(470), S(552));
                g.DrawLine(divider, S(692), S(512), S(692), S(552));
            }

            DrawProtectionItem(g, 248, 518, 1, Loc.T("关键系统进程", "Critical system processes"), Loc.T("核心服务与安全软件", "Core services & security apps"));
            DrawProtectionItem(g, 470, 518, 2, Loc.T("活跃程序", "Active apps"), Loc.T("前台与刚用过的程序", "Foreground & recent apps"));
            DrawProtectionItem(g, 692, 518, 3, Loc.T("手动排除名单", "Manual exclusions"), Loc.F("已排除 {0} 个程序", "{0} program(s) excluded", config.Exclusions.Count));
        }

        private void DrawProtectionItem(Graphics g, float x, float y, int iconKind, string title, string desc)
        {
            float d = 34f;
            using (SolidBrush bg = new SolidBrush(UiTheme.AccentSoft))
                g.FillEllipse(bg, S(x), S(y), S(d), S(d));
            RectangleF ir = R(x + 9, y + 9, 16, 16);
            if (iconKind == 1) Icons.Shield(g, ir, UiTheme.AccentDark, true);
            else if (iconKind == 2) Icons.Wind(g, ir, UiTheme.AccentDark);
            else Icons.ListIcon(g, ir, UiTheme.AccentDark);

            UiTheme.Text(g, title, UiTheme.Font(9.2f, FontStyle.Bold), UiTheme.Ink,
                R(x + 44, y - 6, 174, 22), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, desc, UiTheme.Font(8.1f, FontStyle.Regular), UiTheme.TextSecondary,
                R(x + 44, y + 15, 178, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
        }

        private void PaintOverviewFooter(Graphics g)
        {
            Font f = UiTheme.Font(8.3f, FontStyle.Regular);
            string text = config.KillNonExcluded
                ? Loc.T("清理时会结束未排除的普通程序，系统与安全软件始终受保护", "Cleaning closes non-excluded user programs; system and security apps stay protected")
                : Loc.T("仅释放空闲内存，不会结束任何进程", "Only trims idle memory; no processes are closed");
            float tw = UiTheme.MeasureWidth(g, text, f);
            float centerX = S(224 + 708 / 2f);
            float fy = S(598);
            Icons.Lock(g, new RectangleF(centerX - tw / 2f - S(15), fy + S(2), S(11), S(12)), UiTheme.TextMuted);
            UiTheme.Text(g, text, f, UiTheme.TextMuted,
                new RectangleF(centerX - tw / 2f, fy, tw + S(4), S(18)), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            if (UiTheme.Endfield)
                UiTheme.Text(g, "SECURE.MEM.PROTECT // ONLY IDLE MEMORY IS RELEASED",
                    UiTheme.Number(6.6f, FontStyle.Bold), Color.FromArgb(120, UiTheme.Accent.R, UiTheme.Accent.G, UiTheme.Accent.B),
                    R(224, 612, 708, 16), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }
    }
}
