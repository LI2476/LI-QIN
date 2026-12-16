using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace QingFengMem
{
    internal sealed partial class MainForm
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(UiTheme.Background);

            PaintSidebar(g);
            PaintHeader(g);
            if (page == 0) PaintOverview(g);
            else if (page == 1) PaintExclusions(g);
            else PaintSettings(g);
            PaintWindowButtons(g);
            PaintToast(g);
        }

        private void PaintSidebar(Graphics g)
        {
            float sw = S(UiTheme.SidebarW);
            float sh = S(UiTheme.H);
            using (LinearGradientBrush bg = new LinearGradientBrush(
                new RectangleF(0, 0, sw + 1, sh), UiTheme.SidebarTop, UiTheme.SidebarBottom, 90f))
            {
                g.FillRectangle(bg, 0, 0, sw, sh);
            }

            // Decorative gentle circle.
            GraphicsState saved = g.Save();
            g.SetClip(new RectangleF(0, 0, sw, sh));
            using (SolidBrush c1 = new SolidBrush(Color.FromArgb(9, 255, 255, 255)))
                g.FillEllipse(c1, S(-78), S(UiTheme.H - 188), S(250), S(250));
            g.Restore(saved);

            // Brand tile: reuse the desktop app icon. The amber initials stay as a fallback.
            RectangleF tile = R(14, 18, 48, 48);
            bool drewBrandIcon = false;
            if (appIcon != null)
            {
                try
                {
                    Rectangle iconRect = new Rectangle(
                        (int)Math.Round(tile.X), (int)Math.Round(tile.Y),
                        (int)Math.Round(tile.Width), (int)Math.Round(tile.Height));
                    GraphicsState iconState = g.Save();
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawIcon(appIcon, iconRect);
                    g.Restore(iconState);
                    drewBrandIcon = true;
                }
                catch { drewBrandIcon = false; }
            }
            if (!drewBrandIcon)
            {
                RectangleF plateRect = R(22, 24, 40, 40);
                UiTheme.FillRoundGradient(g, plateRect, S(13), Color.FromArgb(255, 201, 84), Color.FromArgb(240, 137, 28), 60f);
                using (GraphicsPath plate = UiTheme.RoundRect(plateRect, S(13)))
                using (Pen shine = new Pen(Color.FromArgb(70, 255, 255, 255), Math.Max(1f, S(1))))
                    g.DrawPath(shine, plate);
                UiTheme.Text(g, "LI", UiTheme.Number(14.5f, FontStyle.Bold), Color.White, plateRect, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
            UiTheme.Text(g, "LI清", UiTheme.Font(16f, FontStyle.Bold), Color.White, R(72, 19, 76, 26), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("内存清理", "Memory Care"), UiTheme.Font(8.2f, FontStyle.Regular), Color.FromArgb(172, 227, 241, 237), R(72, 43, 78, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            string[] labels = new string[] { Loc.T("概览", "Overview"), Loc.T("排除名单", "Exclusions"), Loc.T("设置", "Settings") };
            for (int i = 0; i < 3; i++)
            {
                float y = 112f + i * 52f;
                RectangleF item = R(14, y, 168, 44);
                bool active = page == i;
                bool hover = !active && IsHover("nav." + i);
                if (active)
                {
                    UiTheme.FillRound(g, item, S(12), Color.FromArgb(34, 255, 255, 255));
                    UiTheme.FillRound(g, R(14, y + 12, 3, 20), S(1.5f), Color.FromArgb(90, 229, 198));
                }
                else if (hover)
                {
                    UiTheme.FillRound(g, item, S(12), Color.FromArgb(16, 255, 255, 255));
                }
                Color fg = active ? Color.White : Color.FromArgb(198, 226, 238, 234);
                RectangleF ir = R(28, y + 12, 20, 20);
                if (i == 0) Icons.Gauge(g, ir, fg);
                else if (i == 1) Icons.Shield(g, ir, fg, true);
                else Icons.Sliders(g, ir, fg);
                UiTheme.Text(g, labels[i], UiTheme.Font(10f, active ? FontStyle.Bold : FontStyle.Regular), fg,
                    R(58, y, 112, 44), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }

            // Social link cards.
            UiTheme.Text(g, Loc.T("链接", "LINKS"), UiTheme.Font(7.4f, FontStyle.Bold), Color.FromArgb(145, 205, 230, 226),
                R(26, 284, 140, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            DrawSidebarLinkCard(g, 306f, "link.github", "GitHub", "@LI2476", false);
            DrawSidebarLinkCard(g, 358f, "link.qq", Loc.T("QQ 主页", "QQ Profile"), "2476540341", true);

            // Language switch.
            UiTheme.Text(g, Loc.T("界面语言", "Language"), UiTheme.Font(7.4f, FontStyle.Bold), Color.FromArgb(145, 205, 230, 226),
                R(26, 424, 140, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            RectangleF lang = R(14, 442, 168, 32);
            UiTheme.FillRound(g, lang, S(10), Color.FromArgb(16, 255, 255, 255));
            UiTheme.StrokeRound(g, lang, S(10), Color.FromArgb(22, 255, 255, 255), Math.Max(1f, S(1)));
            bool en = Loc.IsEnglish;
            DrawLanguageSegment(g, new RectangleF(17, 445, 80, 26), "中文", "lang.zh", !en);
            DrawLanguageSegment(g, new RectangleF(99, 445, 80, 26), "EN", "lang.en", en);

            // Sidebar status card.
            RectangleF status = R(14, UiTheme.H - 108, 168, 64);
            UiTheme.FillRound(g, status, S(14), Color.FromArgb(18, 255, 255, 255));
            UiTheme.StrokeRound(g, status, S(14), Color.FromArgb(24, 255, 255, 255), Math.Max(1f, S(1)));
            bool on = config.AutoClean;
            Color dot = cleaning ? Color.FromArgb(255, 214, 130) : (on ? Color.FromArgb(90, 230, 188) : Color.FromArgb(150, 170, 178));
            using (SolidBrush halo = new SolidBrush(Color.FromArgb(40, dot)))
                g.FillEllipse(halo, S(23), S(UiTheme.H - 108 + 15), S(16), S(16));
            using (SolidBrush core = new SolidBrush(dot))
                g.FillEllipse(core, S(27), S(UiTheme.H - 108 + 19), S(8), S(8));
            string line1 = cleaning ? Loc.T("正在清理内存", "Cleaning memory") : (on ? Loc.T("后台清理中", "Auto clean active") : Loc.T("后台清理已关闭", "Auto clean off"));
            string line2 = on ? Loc.F("每 {0} 分钟自动执行", "Every {0} min", config.IntervalMinutes) : Loc.T("可在概览页开启", "Enable in Overview");
            UiTheme.Text(g, line1, UiTheme.Font(9f, FontStyle.Bold), Color.FromArgb(244, 255, 255, 255),
                R(44, UiTheme.H - 108 + 10, 130, 20), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, line2, UiTheme.Font(8f, FontStyle.Regular), Color.FromArgb(166, 227, 241, 237),
                R(44, UiTheme.H - 108 + 30, 130, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            UiTheme.Text(g, "LI清  v1.4.2", UiTheme.Font(8f, FontStyle.Regular), Color.FromArgb(118, 230, 243, 238),
                R(14, UiTheme.H - 28, 168, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawSidebarLinkCard(Graphics g, float y, string hitId, string title, string subtitle, bool qqBadge)
        {
            RectangleF card = R(14, y, 168, 44);
            bool hover = IsHover(hitId);
            bool pressed = IsPressed(hitId);
            Color fill = pressed ? Color.FromArgb(40, 255, 255, 255)
                : (hover ? Color.FromArgb(26, 255, 255, 255) : Color.FromArgb(15, 255, 255, 255));
            UiTheme.FillRound(g, card, S(11), fill);
            if (hover)
                UiTheme.StrokeRound(g, card, S(11), Color.FromArgb(34, 255, 255, 255), Math.Max(1f, S(1)));

            RectangleF badge = R(24, y + 9, 26, 26);
            if (qqBadge)
                UiTheme.FillRoundGradient(g, badge, S(7), Color.FromArgb(39, 196, 255), Color.FromArgb(6, 142, 214), 60f);
            else
                UiTheme.FillRoundGradient(g, badge, S(7), Color.FromArgb(250, 250, 251), Color.FromArgb(212, 218, 224), 60f);
            UiTheme.Text(g, qqBadge ? "QQ" : "GH", UiTheme.Font(7.4f, FontStyle.Bold),
                qqBadge ? Color.White : Color.FromArgb(36, 41, 47), badge, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);

            UiTheme.Text(g, title, UiTheme.Font(9f, FontStyle.Bold), Color.FromArgb(245, 255, 255, 255),
                R(56, y + 5, 104, 19), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, subtitle, UiTheme.Font(7.5f, FontStyle.Regular), Color.FromArgb(165, 224, 238, 234),
                R(56, y + 23, 106, 15), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            Icons.ArrowRight(g, R(160, y + 15, 12, 12), hover ? Color.White : Color.FromArgb(150, 215, 233, 229));
        }

        private void DrawLanguageSegment(Graphics g, RectangleF logicalRect, string text, string hitId, bool active)
        {
            RectangleF r = new RectangleF(logicalRect.X * scale, logicalRect.Y * scale, logicalRect.Width * scale, logicalRect.Height * scale);
            bool hover = IsHover(hitId);
            if (active)
            {
                UiTheme.FillRound(g, r, S(8), Color.FromArgb(46, 255, 255, 255));
                UiTheme.StrokeRound(g, r, S(8), Color.FromArgb(32, 255, 255, 255), Math.Max(1f, S(1)));
            }
            else if (hover)
            {
                UiTheme.FillRound(g, r, S(8), Color.FromArgb(18, 255, 255, 255));
            }
            Color c = active ? Color.White : Color.FromArgb(175, 222, 238, 234);
            UiTheme.Text(g, text, UiTheme.Font(8.4f, active ? FontStyle.Bold : FontStyle.Regular), c, r,
                UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void PaintHeader(Graphics g)
        {
            string title;
            string subtitle = "";
            if (page == 0) title = Loc.T("内存概览", "Memory Overview");
            else if (page == 1)
            {
                title = Loc.T("排除名单", "Exclusions");
                subtitle = Loc.T("名单中的程序永远不会被清理，可随时添加或移除。", "Programs on this list are never cleaned. Add or remove them anytime.");
            }
            else
            {
                title = Loc.T("设置", "Settings");
                subtitle = Loc.T("按你的习惯调整后台清理与启动方式。", "Adjust background cleaning and startup to your preferences.");
            }

            UiTheme.Text(g, title, UiTheme.Font(19f, FontStyle.Bold), UiTheme.Ink,
                R(224, 46, 480, 36), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            if (subtitle.Length > 0)
                UiTheme.Text(g, subtitle, UiTheme.Font(8.8f, FontStyle.Regular), UiTheme.TextSecondary,
                    R(224, 80, 640, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            if (page == 0)
            {
                bool on = config.AutoClean;
                string text = on ? Loc.T("自动清理运行中", "Auto clean is on") : Loc.T("自动清理已关闭", "Auto clean is off");
                RectangleF pill = R(932 - 154, 52, 154, 30);
                UiTheme.FillRound(g, pill, S(15), on ? UiTheme.AccentSoft : Color.FromArgb(234, 240, 243));
                Color dotColor = on ? UiTheme.Accent : Color.FromArgb(150, 166, 174);
                using (SolidBrush dot = new SolidBrush(dotColor))
                    g.FillEllipse(dot, S(932 - 154 + 15), S(52 + 11), S(8), S(8));
                UiTheme.Text(g, text, UiTheme.Font(8.8f, FontStyle.Bold), on ? UiTheme.AccentDark : UiTheme.TextSecondary,
                    R(932 - 154 + 30, 52, 154 - 38, 30), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }
        }

        private void PaintWindowButtons(Graphics g)
        {
            float btnW = 46f, btnH = 38f;
            RectangleF minR = R(UiTheme.W - btnW * 2f, 0, btnW, btnH);
            RectangleF closeR = R(UiTheme.W - btnW, 0, btnW, btnH);

            bool closeHover = IsHover("win.close") || IsPressed("win.close");
            bool minHover = IsHover("win.min") || IsPressed("win.min");
            if (minHover)
            {
                using (SolidBrush b = new SolidBrush(IsPressed("win.min") ? Color.FromArgb(220, 228, 232) : Color.FromArgb(232, 239, 242)))
                    g.FillRectangle(b, minR);
            }
            if (closeHover)
            {
                using (SolidBrush b = new SolidBrush(IsPressed("win.close") ? Color.FromArgb(196, 54, 59) : Color.FromArgb(229, 72, 77)))
                    g.FillRectangle(b, closeR);
            }

            RectangleF minIcon = new RectangleF(minR.X + S(15), minR.Y + S(12), S(16), S(16));
            RectangleF closeIcon = new RectangleF(closeR.X + S(15), closeR.Y + S(12), S(16), S(16));
            Icons.Minus(g, minIcon, minHover ? UiTheme.Ink : UiTheme.TextSecondary);
            Icons.Close(g, closeIcon, closeHover ? Color.White : UiTheme.TextSecondary);
        }

        private void PaintToast(Graphics g)
        {
            if (string.IsNullOrEmpty(toastMessage)) return;
            Font f = UiTheme.Font(9.3f, FontStyle.Bold);
            float tw = UiTheme.MeasureWidth(g, toastMessage, f);
            float maxW = S(700);
            float pillW = Math.Min(maxW, tw + S(48));
            float pillH = S(38);
            float x = S(224) + (S(708) - pillW) / 2f;
            if (x < S(210)) x = S(210);
            float y = S(UiTheme.H - 56);
            UiTheme.FillRound(g, new RectangleF(x, y + S(3), pillW, pillH), S(19), Color.FromArgb(28, 10, 30, 30));
            UiTheme.FillRound(g, new RectangleF(x, y, pillW, pillH), S(19),
                toastError ? Color.FromArgb(178, 38, 44) : Color.FromArgb(18, 48, 46));
            UiTheme.Text(g, toastMessage, f, Color.White, new RectangleF(x + S(16), y, pillW - S(32), pillH),
                UiTheme.Align.Center, UiTheme.VAlign.Middle, true);
        }

        private void DrawToggle(Graphics g, float x, float y, bool on, bool enabled, bool hover)
        {
            float w = 46f, h = 26f;
            Color bg = on ? UiTheme.Accent : Color.FromArgb(214, 225, 230);
            if (!enabled) bg = on ? UiTheme.MixWithWhite(UiTheme.Accent, 0.45f) : Color.FromArgb(228, 235, 238);
            if (hover && enabled && on) bg = UiTheme.AccentHover;
            if (hover && enabled && !on) bg = Color.FromArgb(196, 211, 218);
            RectangleF track = R(x, y, w, h);
            UiTheme.FillRound(g, track, S(h / 2f), bg);
            float knob = 20f;
            float kx = on ? x + w - knob - 3f : x + 3f;
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(34, 0, 0, 0)))
                g.FillEllipse(shadow, S(kx), S(y + 4.2f), S(knob), S(knob));
            using (SolidBrush kb = new SolidBrush(Color.White))
                g.FillEllipse(kb, S(kx), S(y + 3f), S(knob), S(knob));
        }

        private void DrawPrimaryButton(Graphics g, RectangleF rectLogical, string text, string hitId, bool enabled, bool busy)
        {
            RectangleF r = new RectangleF(rectLogical.X * scale, rectLogical.Y * scale, rectLogical.Width * scale, rectLogical.Height * scale);
            bool hover = enabled && !busy && IsHover(hitId);
            bool pressed = enabled && !busy && IsPressed(hitId);
            Color fill = !enabled || busy ? Color.FromArgb(146, 202, 187)
                : (pressed ? UiTheme.AccentPressed : (hover ? UiTheme.AccentHover : UiTheme.Accent));
            float rad = r.Height / 2f;
            UiTheme.FillRound(g, new RectangleF(r.X, r.Y + S(2), r.Width, r.Height), rad, Color.FromArgb(28, 14, 130, 102));
            UiTheme.FillRound(g, r, rad, fill);
            RectangleF iconRect = new RectangleF(r.X + S(16), r.Y + (r.Height - S(15)) / 2f, S(15), S(15));
            Icons.Wind(g, iconRect, Color.White);
            UiTheme.Text(g, text, UiTheme.Font(9.6f, FontStyle.Bold), Color.White,
                new RectangleF(r.X + S(36), r.Y, r.Width - S(46), r.Height), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawOutlineButton(Graphics g, RectangleF rectLogical, string text, string hitId, Color textColor, Color borderColor, Color hoverFill)
        {
            RectangleF r = new RectangleF(rectLogical.X * scale, rectLogical.Y * scale, rectLogical.Width * scale, rectLogical.Height * scale);
            bool hover = IsHover(hitId);
            bool pressed = IsPressed(hitId);
            Color fill = pressed ? Color.FromArgb(235, 243, 244) : (hover ? hoverFill : Color.White);
            UiTheme.FillRound(g, r, S(10), fill);
            UiTheme.StrokeRound(g, r, S(10), borderColor, Math.Max(1f, S(1)));
            UiTheme.Text(g, text, UiTheme.Font(8.8f, FontStyle.Bold), textColor, r, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawSmallPillButton(Graphics g, RectangleF rectLogical, string text, string hitId, Color fill, Color hoverFill, Color textColor)
        {
            RectangleF r = new RectangleF(rectLogical.X * scale, rectLogical.Y * scale, rectLogical.Width * scale, rectLogical.Height * scale);
            bool hover = IsHover(hitId);
            bool pressed = IsPressed(hitId);
            Color bg = pressed ? UiTheme.MixWithWhite(hoverFill, 0.1f) : (hover ? hoverFill : fill);
            UiTheme.FillRound(g, r, r.Height / 2f, bg);
            UiTheme.Text(g, text, UiTheme.Font(8.4f, FontStyle.Bold), textColor, r, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }
    }
}
