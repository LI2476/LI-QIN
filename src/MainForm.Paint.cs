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
            // v2.3: scale the fixed design surface to the resized client area.
            if (viewFitX > 0f && viewFitY > 0f && (Math.Abs(viewFitX - 1f) > 0.001f || Math.Abs(viewFitY - 1f) > 0.001f))
                g.ScaleTransform(viewFitX, viewFitY);
            PaintContentBackground(g);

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
            if (UiTheme.Endfield)
            {
                // Endfield style: signal-yellow chamfered plate with a black LI monogram.
                using (GraphicsPath plate = UiTheme.ChamferRect(tile, S(9)))
                using (SolidBrush b = new SolidBrush(UiTheme.Accent)) g.FillPath(b, plate);
                using (SolidBrush ink = new SolidBrush(UiTheme.OnAccent))
                {
                    PointF[] slash = new PointF[] { new PointF(S(41), S(25)), new PointF(S(54), S(25)), new PointF(S(39), S(59)), new PointF(S(26), S(59)) };
                    g.FillPolygon(ink, slash);
                    g.FillPolygon(ink, new PointF[] { new PointF(S(29), S(39)), new PointF(S(48), S(39)), new PointF(S(45), S(45)), new PointF(S(26), S(45)) });
                }
                UiTheme.Text(g, "LI", UiTheme.Number(13.5f, FontStyle.Bold), UiTheme.OnAccent, R(45, 25, 22, 36), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
                drewBrandIcon = true;
            }
            else if (appIcon != null)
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
            if (UiTheme.Endfield)
                UiTheme.Text(g, "ENDFIELD // PROTOCOL", UiTheme.Number(6.8f, FontStyle.Bold), UiTheme.Accent,
                    R(72, 43, 118, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            else
                UiTheme.Text(g, Loc.T("内存清理", "Memory Care"), UiTheme.Font(8.2f, FontStyle.Regular), Color.FromArgb(172, 227, 241, 237), R(72, 43, 78, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            string[] labels = new string[] { Loc.T("概览", "Overview"), Loc.T("排除名单", "Exclusions"), Loc.T("设置", "Settings") };
            for (int i = 0; i < 3; i++)
            {
                float y = 112f + i * 52f;
                RectangleF item = R(14, y, 168, 44);
                bool active = page == i;
                bool hover = !active && IsHover("nav." + i);
                Color fg = Color.FromArgb(198, 226, 238, 234);
                if (UiTheme.Endfield)
                {
                    if (active)
                    {
                        using (GraphicsPath chip = UiTheme.ChamferRect(item, S(8)))
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                            g.FillPath(b, chip);
                        UiTheme.FillRound(g, R(14, y, 4, 44), S(1f), UiTheme.Accent);
                    }
                    else if (hover)
                    {
                        using (GraphicsPath chip = UiTheme.ChamferRect(item, S(8)))
                        using (SolidBrush b = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
                            g.FillPath(b, chip);
                    }
                    fg = active ? UiTheme.Accent : Color.FromArgb(174, 184, 196);
                }
                else
                {
                    if (active)
                    {
                        UiTheme.FillRound(g, item, S(12), Color.FromArgb(34, 255, 255, 255));
                        UiTheme.FillRound(g, R(14, y + 12, 3, 20), S(1.5f), Color.FromArgb(90, 229, 198));
                    }
                    else if (hover)
                    {
                        UiTheme.FillRound(g, item, S(12), Color.FromArgb(16, 255, 255, 255));
                    }
                    fg = active ? UiTheme.OnAccent : Color.FromArgb(198, 226, 238, 234);
                }
                RectangleF ir = R(28, y + 12, 20, 20);
                if (i == 0) Icons.Gauge(g, ir, fg);
                else if (i == 1) Icons.Shield(g, ir, fg, true);
                else Icons.Sliders(g, ir, fg);
                UiTheme.Text(g, labels[i], UiTheme.Font(10f, active ? FontStyle.Bold : FontStyle.Regular), fg,
                    R(58, y, 112, 44), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
                if (UiTheme.Endfield && active)
                    UiTheme.Text(g, "0" + (i + 1), UiTheme.Font(7.6f, FontStyle.Bold), UiTheme.Accent,
                        R(148, y, 28, 44), UiTheme.Align.Right, UiTheme.VAlign.Middle, false);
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

            if (UiTheme.Endfield)
            {
                // v2.3: yellow/black hazard strip above the status card — a signature
                // of the Endfield industrial HUD look.
                GraphicsState hz = g.Save();
                g.SetClip(R(14, 490, 168, 12));
                using (SolidBrush yb = new SolidBrush(UiTheme.Accent))
                {
                    for (float hx = -12f; hx < 190f; hx += 16f)
                    {
                        PointF[] stripe = new PointF[]
                        {
                            new PointF(S(hx), S(502f)), new PointF(S(hx + 8f), S(502f)),
                            new PointF(S(hx + 20f), S(490f)), new PointF(S(hx + 12f), S(490f))
                        };
                        g.FillPolygon(yb, stripe);
                    }
                }
                g.Restore(hz);
            }

            // Sidebar status card.
            RectangleF status = R(14, UiTheme.H - 108, 168, 64);
            UiTheme.FillRound(g, status, S(14), Color.FromArgb(18, 255, 255, 255));
            UiTheme.StrokeRound(g, status, S(14), Color.FromArgb(24, 255, 255, 255), Math.Max(1f, S(1)));
            bool on = config.AutoClean;
            Color dot = cleaning ? Color.FromArgb(255, 214, 130) : (on ? Color.FromArgb(90, 230, 188) : Color.FromArgb(150, 170, 178));
            if (UiTheme.Endfield) dot = cleaning ? Color.FromArgb(255, 170, 60) : (on ? UiTheme.Accent : Color.FromArgb(120, 128, 138));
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

            UiTheme.Text(g, "LI清  v" + EditionInfo.Version, UiTheme.Font(8f, FontStyle.Regular), Color.FromArgb(118, 230, 243, 238),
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
            if (!qqBadge)
            {
                // Gentle reminder asking visitors to star the project on GitHub.
                RectangleF star = R(98, y + 6, 46, 16);
                UiTheme.FillRound(g, star, S(8), Color.FromArgb(46, 255, 196, 92));
                UiTheme.Text(g, "★ Star", UiTheme.Font(6.8f, FontStyle.Bold), Color.FromArgb(255, 250, 202, 96),
                    star, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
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
                if (UiTheme.Endfield)
                {
                    using (GraphicsPath chip = UiTheme.ChamferRect(r, S(5)))
                    using (SolidBrush b = new SolidBrush(UiTheme.Accent)) g.FillPath(b, chip);
                }
                else
                {
                    UiTheme.FillRound(g, r, S(8), Color.FromArgb(46, 255, 255, 255));
                    UiTheme.StrokeRound(g, r, S(8), Color.FromArgb(32, 255, 255, 255), Math.Max(1f, S(1)));
                }
            }
            else if (hover)
            {
                UiTheme.FillRound(g, r, S(8), Color.FromArgb(18, 255, 255, 255));
            }
            Color c = active ? UiTheme.OnAccent : Color.FromArgb(175, 222, 238, 234);
            if (UiTheme.Endfield && active) c = UiTheme.OnAccent;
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

            if (UiTheme.Endfield)
            {
                // v2.3: Endfield industrial HUD header — yellow slash, bold title,
                // and a technical SYS subtitle in the numeral font.
                using (SolidBrush slash = new SolidBrush(UiTheme.Accent))
                {
                    PointF[] mark = new PointF[]
                    {
                        new PointF(S(210f), S(44f)), new PointF(S(217f), S(44f)),
                        new PointF(S(209f), S(82f)), new PointF(S(202f), S(82f))
                    };
                    g.FillPolygon(slash, mark);
                }
                UiTheme.Text(g, title, UiTheme.Font(19f, FontStyle.Bold), UiTheme.Ink,
                    R(228, 44, 470, 34), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
                string tech = page == 0
                    ? "SYS // MEMORY MONITOR · REALTIME"
                    : (page == 1 ? "SYS // PROCESS CONTROL · EXCLUSIONS" : "SYS // CONFIGURATION");
                UiTheme.Text(g, tech, UiTheme.Number(7.4f, FontStyle.Bold), UiTheme.Accent,
                    R(228, 79, 640, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }
            else
            {
                UiTheme.Text(g, title, UiTheme.Font(19f, FontStyle.Bold), UiTheme.Ink,
                    R(224, 46, 480, 36), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
                if (subtitle.Length > 0)
                    UiTheme.Text(g, subtitle, UiTheme.Font(8.8f, FontStyle.Regular), UiTheme.TextSecondary,
                        R(224, 80, 640, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            }

            if (page == 0)
            {
                bool on = config.AutoClean;
                string text = on ? Loc.T("自动清理运行中", "Auto clean is on") : Loc.T("自动清理已关闭", "Auto clean is off");
                RectangleF pill = R(932 - 154, 52, 154, 30);
                UiTheme.FillRound(g, pill, S(15), on ? UiTheme.AccentSoft : UiTheme.SegBg);
                Color dotColor = on ? UiTheme.Accent : UiTheme.TextMuted;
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
                using (SolidBrush b = new SolidBrush(IsPressed("win.min") ? UiTheme.ButtonPressed : UiTheme.WindowBtnHover))
                    g.FillRectangle(b, minR);
            }
            if (closeHover)
            {
                using (SolidBrush b = new SolidBrush(IsPressed("win.close") ? Color.FromArgb(196, 54, 59) : UiTheme.WindowCloseHover))
                    g.FillRectangle(b, closeR);
            }

            RectangleF minIcon = new RectangleF(minR.X + S(15), minR.Y + S(12), S(16), S(16));
            RectangleF closeIcon = new RectangleF(closeR.X + S(15), closeR.Y + S(12), S(16), S(16));
            Icons.Minus(g, minIcon, minHover ? UiTheme.Ink : UiTheme.WindowBtnFg);
            Icons.Close(g, closeIcon, closeHover ? Color.White : UiTheme.WindowBtnFg);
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
            Color bg = on ? UiTheme.Accent : UiTheme.ToggleOff;
            if (!enabled) bg = on ? UiTheme.ToggleOnDisabled : UiTheme.ToggleOffDisabled;
            if (hover && enabled && on) bg = UiTheme.AccentHover;
            if (hover && enabled && !on) bg = UiTheme.ToggleOffHover;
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
            Color fill = !enabled || busy ? UiTheme.ToggleOnDisabled
                : (pressed ? UiTheme.AccentPressed : (hover ? UiTheme.AccentHover : UiTheme.Accent));
            float rad = r.Height / 2f;
            UiTheme.FillRound(g, new RectangleF(r.X, r.Y + S(2), r.Width, r.Height), rad, Color.FromArgb(28, UiTheme.Accent));
            UiTheme.FillRound(g, r, rad, fill);
            RectangleF iconRect = new RectangleF(r.X + S(16), r.Y + (r.Height - S(15)) / 2f, S(15), S(15));
            Icons.Wind(g, iconRect, UiTheme.OnAccent);
            UiTheme.Text(g, text, UiTheme.Font(9.6f, FontStyle.Bold), UiTheme.OnAccent,
                new RectangleF(r.X + S(36), r.Y, r.Width - S(46), r.Height), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawOutlineButton(Graphics g, RectangleF rectLogical, string text, string hitId, Color textColor, Color borderColor, Color hoverFill)
        {
            RectangleF r = new RectangleF(rectLogical.X * scale, rectLogical.Y * scale, rectLogical.Width * scale, rectLogical.Height * scale);
            bool hover = IsHover(hitId);
            bool pressed = IsPressed(hitId);
            Color fill = pressed ? UiTheme.ButtonPressed : (hover ? hoverFill : UiTheme.ButtonSurface);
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
