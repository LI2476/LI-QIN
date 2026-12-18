using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace QingFengMem
{
    internal static class UiTheme
    {
        public const float W = 960f;
        public const float H = 636f;
        public const float SidebarW = 196f;

        public static string Style = "classic";
        public static bool IsDark = false;

        /// <summary>Content area in design coordinates (logical * scale), matching S()/R().</summary>
        public static RectangleF DesignContentRect(float scale)
        {
            float s = scale > 0f ? scale : 1f;
            return new RectangleF(SidebarW * s, 0f, (W - SidebarW) * s, H * s);
        }

        /// <summary>Center-crop an image of the given pixel size into a target rect (cover mode).</summary>
        public static RectangleF CoverRect(RectangleF target, int imageWidth, int imageHeight)
        {
            if (imageWidth <= 0 || imageHeight <= 0) return target;
            float ir = imageWidth / (float)imageHeight;
            float br = target.Width / target.Height;
            if (ir > br)
            {
                float nw = target.Height * ir;
                return new RectangleF(target.X - (nw - target.Width) / 2f, target.Y, nw, target.Height);
            }
            float nh = target.Width / ir;
            return new RectangleF(target.X, target.Y - (nh - target.Height) / 2f, target.Width, nh);
        }

        public static Color Background = Color.FromArgb(244, 247, 249);
        public static Color SidebarTop = Color.FromArgb(12, 47, 44);
        public static Color SidebarBottom = Color.FromArgb(9, 57, 51);
        public static Color Card = Color.White;
        public static Color CardGradTop = Color.White;
        public static Color CardGradBottom = Color.White;
        public static Color CardBorder = Color.FromArgb(228, 236, 239);
        public static Color Ink = Color.FromArgb(16, 40, 45);
        public static Color TextSecondary = Color.FromArgb(92, 113, 122);
        public static Color TextMuted = Color.FromArgb(140, 158, 166);
        public static Color Accent = Color.FromArgb(14, 164, 127);
        public static Color AccentHover = Color.FromArgb(12, 148, 115);
        public static Color AccentPressed = Color.FromArgb(10, 127, 99);
        public static Color AccentDark = Color.FromArgb(11, 107, 87);
        public static Color AccentSoft = Color.FromArgb(231, 247, 242);
        public static Color AccentLight = Color.FromArgb(72, 214, 175);
        public static Color Teal = Color.FromArgb(45, 212, 191);
        public static Color Danger = Color.FromArgb(220, 68, 74);
        public static Color DangerSoft = Color.FromArgb(253, 236, 236);
        public static Color DangerBorder = Color.FromArgb(247, 205, 207);
        public static Color Warning = Color.FromArgb(232, 145, 20);
        public static Color Track = Color.FromArgb(233, 240, 243);
        public static Color InputBg = Color.FromArgb(245, 248, 250);
        public static Color InputBorder = Color.FromArgb(224, 233, 237);
        public static Color RowHover = Color.FromArgb(247, 251, 251);
        public static Color RowBg = Color.FromArgb(248, 250, 251);
        public static Color RowAlt = Color.FromArgb(247, 250, 251);
        public static Color Divider = Color.FromArgb(237, 242, 245);
        public static Color SegBg = Color.FromArgb(238, 243, 246);
        public static Color SegHover = Color.FromArgb(227, 236, 239);
        public static Color SegActiveText = Color.White;
        public static Color ToggleOff = Color.FromArgb(214, 225, 230);
        public static Color ToggleOffHover = Color.FromArgb(196, 211, 218);
        public static Color ToggleOffDisabled = Color.FromArgb(228, 235, 238);
        public static Color ToggleOnDisabled = Color.FromArgb(146, 202, 187);
        public static Color DisabledBg = Color.FromArgb(238, 242, 244);
        public static Color ButtonSurface = Color.White;
        public static Color ButtonPressed = Color.FromArgb(235, 243, 244);
        public static Color WindowBtnHover = Color.FromArgb(16, 22, 55, 58);
        public static Color WindowCloseHover = Color.FromArgb(220, 68, 74);
        public static Color GlassGlow = Color.FromArgb(40, 255, 255, 255);
        public static Color ScrollThumb = Color.FromArgb(154, 205, 192);
        // Endfield style additions (yellow-black industrial HUD with chamfered panels).
        public static bool Endfield = false;
        public static Color OnAccent = Color.White;
        public static Color WindowBtnFg = Color.FromArgb(92, 113, 122);
        public static bool FlatEndfield = false;

        // v2.3: card-background opacity (0.35 - 1.0). Applied to card fills only,
        // leaving the whole window fully opaque so text and controls stay crisp.
        public static float CardAlpha = 1.0f;
        private static Color _cardBase = Color.White;
        private static Color _cardTopBase = Color.White;
        private static Color _cardBottomBase = Color.White;
        private static Color _cardBorderBase = Color.White;

        public static Color Mix(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * t),
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        public static void SetPalette(Color background, Color sidebarTop, Color sidebarBottom, Color accent, bool hasBackground)
        {
            SetPalette(background, sidebarTop, sidebarBottom, accent, hasBackground, "classic", false);
        }

        public static void SetPalette(Color background, Color sidebarTop, Color sidebarBottom, Color accent, bool hasBackground, string uiStyle, bool dark)
        {
            Style = uiStyle;
            IsDark = dark;
            Endfield = uiStyle == "endfield";
            FlatEndfield = Endfield;
            // v2.4: every icon switches to the tactical Endfield glyph set together
            // with the palette, so the whole UI reads as one HUD language.
            Icons.Tactical = Endfield;
            OnAccent = Color.White;
            WindowBtnFg = dark ? Color.FromArgb(174, 194, 202) : Color.FromArgb(92, 113, 122);
            Background = background;
            SidebarTop = sidebarTop;
            SidebarBottom = sidebarBottom;
            Accent = accent;
            AccentHover = Mix(accent, dark ? Color.White : Color.Black, 0.10f);
            AccentPressed = Mix(accent, dark ? Color.White : Color.Black, 0.20f);
            AccentDark = dark ? Mix(accent, Color.White, 0.42f) : Mix(accent, Color.Black, 0.42f);
            AccentSoft = dark ? Mix(background, accent, 0.16f) : Mix(accent, Color.White, 0.88f);
            AccentLight = Mix(accent, Color.White, 0.48f);
            Teal = Mix(accent, Color.White, 0.30f);

            if (!dark)
            {
                Ink = Color.FromArgb(16, 40, 45);
                TextSecondary = Color.FromArgb(92, 113, 122);
                TextMuted = Color.FromArgb(140, 158, 166);
                Danger = Color.FromArgb(220, 68, 74);
                DangerSoft = Color.FromArgb(253, 236, 236);
                DangerBorder = Color.FromArgb(247, 205, 207);
                Warning = Color.FromArgb(232, 145, 20);
                Track = Color.FromArgb(233, 240, 243);
                InputBg = hasBackground ? Color.FromArgb(246, 249, 251) : Color.FromArgb(245, 248, 250);
                InputBorder = Color.FromArgb(224, 233, 237);
                RowHover = hasBackground ? Color.FromArgb(225, 255, 255, 255) : Color.FromArgb(247, 251, 251);
                RowBg = Color.FromArgb(248, 250, 251);
                RowAlt = Color.FromArgb(247, 250, 251);
                Divider = Color.FromArgb(237, 242, 245);
                SegBg = Color.FromArgb(238, 243, 246);
                SegHover = Color.FromArgb(227, 236, 239);
                SegActiveText = Color.White;
                ToggleOff = Color.FromArgb(214, 225, 230);
                ToggleOffHover = Color.FromArgb(196, 211, 218);
                ToggleOffDisabled = Color.FromArgb(228, 235, 238);
                ToggleOnDisabled = Mix(accent, Color.White, 0.45f);
                DisabledBg = Color.FromArgb(238, 242, 244);
                ButtonSurface = Style == "liquid" ? Color.FromArgb(205, 255, 255, 255) : Color.White;
                ButtonPressed = Color.FromArgb(235, 243, 244);
                WindowBtnHover = Color.FromArgb(16, 22, 55, 58);
                WindowCloseHover = Color.FromArgb(220, 68, 74);
                ScrollThumb = Color.FromArgb(154, 205, 192);

                if (Style == "classic")
                {
                    Card = hasBackground ? Color.FromArgb(236, 255, 255, 255) : Color.White;
                    CardGradTop = Card;
                    CardGradBottom = Card;
                    CardBorder = hasBackground ? Color.FromArgb(145, 255, 255, 255) : Color.FromArgb(228, 236, 239);
                }
                else if (Style == "liquid")
                {
                    Card = Color.FromArgb(192, 255, 255, 255);
                    CardGradTop = Color.FromArgb(224, 255, 255, 255);
                    CardGradBottom = Color.FromArgb(156, 249, 255, 255);
                    CardBorder = Color.FromArgb(205, 255, 255, 255);
                }
                else if (Style == "frosted")
                {
                    Card = Color.FromArgb(214, 255, 255, 255);
                    CardGradTop = Color.FromArgb(228, 255, 255, 255);
                    CardGradBottom = Color.FromArgb(188, 247, 252, 252);
                    CardBorder = Color.FromArgb(170, 255, 255, 255);
                }
                else
                {
                    Card = Color.FromArgb(250, 255, 255, 255);
                    CardGradTop = Card;
                    CardGradBottom = Card;
                    CardBorder = Color.FromArgb(214, 223, 228);
                }
            }
            else
            {
                Color surface = Color.FromArgb(
                    Math.Min(255, background.R + 12),
                    Math.Min(255, background.G + 15),
                    Math.Min(255, background.B + 18));
                Ink = Color.FromArgb(236, 244, 246);
                TextSecondary = Color.FromArgb(174, 194, 202);
                TextMuted = Color.FromArgb(130, 153, 164);
                Danger = Color.FromArgb(246, 112, 116);
                DangerSoft = Color.FromArgb(70, 32, 37);
                DangerBorder = Color.FromArgb(126, 62, 68);
                Warning = Color.FromArgb(244, 170, 66);
                Track = Color.FromArgb(42, 54, 61);
                InputBg = Color.FromArgb(Math.Min(255, background.R + 22), Math.Min(255, background.G + 26), Math.Min(255, background.B + 30));
                InputBorder = Color.FromArgb(64, 81, 91);
                RowHover = Color.FromArgb(46, 66, 72);
                RowBg = Color.FromArgb(Math.Min(255, surface.R + 12), Math.Min(255, surface.G + 14), Math.Min(255, surface.B + 16));
                RowAlt = Color.FromArgb(Math.Min(255, surface.R + 6), Math.Min(255, surface.G + 8), Math.Min(255, surface.B + 10));
                Divider = Color.FromArgb(50, 65, 74);
                SegBg = Color.FromArgb(31, 43, 50);
                SegHover = Color.FromArgb(52, 69, 77);
                SegActiveText = Color.White;
                ToggleOff = Color.FromArgb(70, 88, 98);
                ToggleOffHover = Color.FromArgb(88, 108, 119);
                ToggleOffDisabled = Color.FromArgb(54, 67, 75);
                ToggleOnDisabled = Mix(accent, background, 0.55f);
                DisabledBg = Color.FromArgb(45, 59, 67);
                ButtonSurface = Style == "liquid" ? Color.FromArgb(62, 255, 255, 255) : Color.FromArgb(34, 47, 54);
                ButtonPressed = Color.FromArgb(58, 78, 88);
                WindowBtnHover = Color.FromArgb(34, 255, 255, 255);
                WindowCloseHover = Color.FromArgb(220, 68, 74);
                ScrollThumb = Color.FromArgb(92, 120, 128);

                if (Style == "classic")
                {
                    Card = surface;
                    CardGradTop = surface;
                    CardGradBottom = surface;
                    CardBorder = Color.FromArgb(50, 64, 74);
                }
                else if (Style == "liquid")
                {
                    Card = Color.FromArgb(188, 30, 42, 50);
                    CardGradTop = Color.FromArgb(222, 60, 78, 90);
                    CardGradBottom = Color.FromArgb(148, 26, 37, 44);
                    CardBorder = Color.FromArgb(160, 130, 165, 178);
                }
                else if (Style == "frosted")
                {
                    Card = Color.FromArgb(214, 28, 39, 46);
                    CardGradTop = Color.FromArgb(228, 48, 64, 74);
                    CardGradBottom = Color.FromArgb(184, 24, 34, 41);
                    CardBorder = Color.FromArgb(120, 114, 140, 152);
                }
                else
                {
                    Card = Color.FromArgb(246, surface.R, surface.G, surface.B);
                    CardGradTop = Card;
                    CardGradBottom = Card;
                    CardBorder = Color.FromArgb(58, 74, 84);
                }
            }

            if (Endfield)
            {
                // Endfield style: near-black panels, strong yellow signal color, chamfered HUD geometry.
                Background = Color.FromArgb(16, 18, 21);
                SidebarTop = Color.FromArgb(8, 9, 11);
                SidebarBottom = Color.FromArgb(22, 24, 28);
                Accent = Color.FromArgb(255, 210, 0);
                AccentHover = Color.FromArgb(255, 222, 64);
                AccentPressed = Color.FromArgb(226, 182, 0);
                AccentDark = Color.FromArgb(255, 210, 0);
                AccentSoft = Color.FromArgb(44, 255, 210, 0);
                AccentLight = Color.FromArgb(255, 232, 120);
                Teal = Color.FromArgb(255, 210, 0);
                OnAccent = Color.FromArgb(14, 16, 19);
                Ink = Color.FromArgb(238, 240, 243);
                TextSecondary = Color.FromArgb(168, 176, 186);
                TextMuted = Color.FromArgb(112, 120, 131);
                Danger = Color.FromArgb(255, 104, 96);
                DangerSoft = Color.FromArgb(52, 24, 26);
                DangerBorder = Color.FromArgb(96, 42, 44);
                Warning = Color.FromArgb(255, 190, 60);
                Track = Color.FromArgb(54, 58, 66);
                InputBg = Color.FromArgb(26, 29, 34);
                InputBorder = Color.FromArgb(66, 72, 82);
                RowHover = Color.FromArgb(40, 44, 52);
                RowBg = Color.FromArgb(30, 33, 39);
                RowAlt = Color.FromArgb(28, 31, 36);
                Divider = Color.FromArgb(54, 60, 70);
                SegBg = Color.FromArgb(26, 29, 34);
                SegHover = Color.FromArgb(46, 51, 60);
                SegActiveText = Color.FromArgb(14, 16, 19);
                ToggleOff = Color.FromArgb(74, 82, 94);
                ToggleOffHover = Color.FromArgb(96, 106, 120);
                ToggleOffDisabled = Color.FromArgb(50, 56, 66);
                ToggleOnDisabled = Color.FromArgb(120, 106, 50);
                DisabledBg = Color.FromArgb(44, 48, 56);
                ButtonSurface = Color.FromArgb(28, 31, 37);
                ButtonPressed = Color.FromArgb(52, 57, 66);
                WindowBtnHover = Color.FromArgb(38, 255, 255, 255);
                WindowBtnFg = Color.FromArgb(168, 176, 186);
                WindowCloseHover = Color.FromArgb(214, 64, 56);
                Card = Color.FromArgb(30, 33, 39);
                CardGradTop = Color.FromArgb(36, 39, 46);
                CardGradBottom = Color.FromArgb(23, 25, 30);
                CardBorder = Color.FromArgb(66, 72, 82);
                ScrollThumb = Color.FromArgb(112, 106, 52);
            }

            // Snapshot the palette card colors, then apply the v2.3 card alpha.
            _cardBase = Card;
            _cardTopBase = CardGradTop;
            _cardBottomBase = CardGradBottom;
            _cardBorderBase = CardBorder;
            ApplyCardAlpha();
        }

        /// <summary>Set card-background alpha (0.35 - 1.0); 1.0 keeps the palette untouched.</summary>
        public static void SetCardAlpha(float alpha)
        {
            if (float.IsNaN(alpha)) alpha = 1.0f;
            if (alpha < 0.35f) alpha = 0.35f;
            if (alpha > 1.0f) alpha = 1.0f;
            CardAlpha = alpha;
            ApplyCardAlpha();
        }

        private static void ApplyCardAlpha()
        {
            if (CardAlpha >= 0.999f)
            {
                Card = _cardBase;
                CardGradTop = _cardTopBase;
                CardGradBottom = _cardBottomBase;
                CardBorder = _cardBorderBase;
                return;
            }
            int a = (int)Math.Round(CardAlpha * 255f);
            Card = Color.FromArgb(a, _cardBase.R, _cardBase.G, _cardBase.B);
            CardGradTop = Color.FromArgb(a, _cardTopBase.R, _cardTopBase.G, _cardTopBase.B);
            CardGradBottom = Color.FromArgb(a, _cardBottomBase.R, _cardBottomBase.G, _cardBottomBase.B);
            CardBorder = Color.FromArgb(Math.Min(255, a + 40), _cardBorderBase.R, _cardBorderBase.G, _cardBorderBase.B);
        }

        private static readonly Dictionary<string, Font> FontCache = new Dictionary<string, Font>();
        private static readonly StringFormat[, ,] Formats = new StringFormat[3, 3, 2];

        static UiTheme()
        {
            for (int h = 0; h < 3; h++)
            {
                for (int v = 0; v < 3; v++)
                {
                    for (int e = 0; e < 2; e++)
                    {
                        StringFormat sf = new StringFormat();
                        sf.Alignment = h == 0 ? StringAlignment.Near : (h == 1 ? StringAlignment.Center : StringAlignment.Far);
                        sf.LineAlignment = v == 0 ? StringAlignment.Near : (v == 1 ? StringAlignment.Center : StringAlignment.Far);
                        sf.FormatFlags = StringFormatFlags.NoWrap;
                        sf.Trimming = StringTrimming.EllipsisCharacter;
                        Formats[h, v, e] = sf;
                    }
                }
            }
        }

        public static Font Font(float points, FontStyle style)
        {
            return GetFont("Microsoft YaHei UI", points, style, false);
        }

        public static Font Number(float points, FontStyle style)
        {
            return GetFont("Segoe UI", points, style, true);
        }

        private static Font GetFont(string family, float points, FontStyle style, bool numeric)
        {
            string key = family + "|" + points.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "|" + ((int)style).ToString();
            Font f;
            if (FontCache.TryGetValue(key, out f)) return f;
            try
            {
                f = new Font(family, points, style, GraphicsUnit.Point);
            }
            catch
            {
                f = new Font(numeric ? "Arial" : "Microsoft YaHei", points, style, GraphicsUnit.Point);
            }
            if (!numeric && !string.Equals(f.Name, family, StringComparison.OrdinalIgnoreCase))
            {
                f.Dispose();
                try { f = new Font("Microsoft YaHei", points, style, GraphicsUnit.Point); }
                catch { f = new Font(SystemFonts.DefaultFont.FontFamily, points, style, GraphicsUnit.Point); }
            }
            FontCache[key] = f;
            return f;
        }

        public static GraphicsPath ChamferRect(RectangleF r, float cut)
        {
            float max = Math.Min(r.Width, r.Height) / 3f;
            if (cut > max) cut = max;
            if (cut < 0.5f) cut = 0.5f;
            GraphicsPath p = new GraphicsPath();
            p.AddPolygon(new PointF[]
            {
                new PointF(r.X + cut, r.Y), new PointF(r.Right, r.Y),
                new PointF(r.Right, r.Bottom - cut), new PointF(r.Right - cut, r.Bottom),
                new PointF(r.X, r.Bottom), new PointF(r.X, r.Y + cut)
            });
            return p;
        }

        public static Color AccentText(float alpha)
        {
            Color c = OnAccent;
            return Color.FromArgb((int)Math.Round(alpha * c.A), c.R, c.G, c.B);
        }

        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float max = Math.Min(r.Width, r.Height) / 2f;
            if (radius <= 0.01f)
            {
                p.AddRectangle(r);
                return p;
            }
            if (radius > max) radius = max;
            float d = radius * 2f;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void FillRound(Graphics g, RectangleF r, float radius, Color color)
        {
            using (GraphicsPath p = RoundRect(r, radius))
            using (SolidBrush b = new SolidBrush(color))
            {
                g.FillPath(b, p);
            }
        }

        public static void StrokeRound(Graphics g, RectangleF r, float radius, Color color, float width)
        {
            using (GraphicsPath p = RoundRect(r, radius))
            using (Pen pen = new Pen(color, width))
            {
                pen.Alignment = PenAlignment.Center;
                g.DrawPath(pen, p);
            }
        }

        public static void FillRoundGradient(Graphics g, RectangleF r, float radius, Color c1, Color c2, float angle)
        {
            using (GraphicsPath p = RoundRect(r, radius))
            using (LinearGradientBrush b = new LinearGradientBrush(r, c1, c2, angle))
            {
                g.FillPath(b, p);
            }
        }

        public static void DrawCard(Graphics g, RectangleF r, float radius, float scale)
        {
            string style = Style;
            if (style == "endfield")
            {
                float cut = 14f * scale;
                using (GraphicsPath p = ChamferRect(r, cut))
                using (LinearGradientBrush b = new LinearGradientBrush(r, CardGradTop, CardGradBottom, 90f))
                    g.FillPath(b, p);
                using (GraphicsPath p = ChamferRect(r, cut))
                using (Pen pen = new Pen(CardBorder, Math.Max(1f, scale)))
                    g.DrawPath(pen, p);
                using (SolidBrush accent = new SolidBrush(Accent))
                {
                    g.FillRectangle(accent, r.X + 14f * scale, r.Y, 44f * scale, 3f * scale);
                    g.FillRectangle(accent, r.Right - 12f * scale, r.Bottom - 5f * scale, 8f * scale, 3f * scale);
                    PointF[] tri = new PointF[]
                    {
                        new PointF(r.Right - 30f * scale, r.Y), new PointF(r.Right - 14f * scale, r.Y),
                        new PointF(r.Right - 22f * scale, r.Y + 8f * scale), new PointF(r.Right - 38f * scale, r.Y + 8f * scale)
                    };
                    g.FillPolygon(accent, tri);
                }
                return;
            }
            if (style == "minimal")
            {
                float minRadius = Math.Min(7f * scale, Math.Min(r.Width, r.Height) / 2f);
                FillRound(g, r, minRadius, Card);
                StrokeRound(g, r, minRadius, CardBorder, Math.Max(1f, scale));
                using (SolidBrush accentLine = new SolidBrush(Color.FromArgb(IsDark ? 190 : 165, Accent)))
                    g.FillRectangle(accentLine, r.X + minRadius, r.Y, Math.Max(1f, r.Width - minRadius * 2f), Math.Max(1f, 1.6f * scale));
                return;
            }

            if (style == "liquid")
            {
                // v2.4: much stronger "wet glass" look — a colored refraction halo,
                // a deep glass body, a bright top gloss band, a lower reflection and
                // a double rim so the surface reads as thick, translucent liquid.
                float lr = radius * 1.18f;
                FillRound(g, new RectangleF(r.X - 4f * scale, r.Y - 3f * scale, r.Width + 8f * scale, r.Height + 9f * scale), lr + 3f * scale, Color.FromArgb(IsDark ? 42 : 34, Accent));
                FillRound(g, new RectangleF(r.X - 2f * scale, r.Y - 1f * scale, r.Width + 4f * scale, r.Height + 6f * scale), lr + 1.5f * scale, Color.FromArgb(IsDark ? 60 : 46, AccentLight));
                FillRound(g, new RectangleF(r.X, r.Y + 4f * scale, r.Width, r.Height + 2f * scale), lr, Color.FromArgb(IsDark ? 120 : 40, 0, 0, 0));
                FillRoundGradient(g, r, lr, CardGradTop, CardGradBottom, 90f);
                GraphicsState state = g.Save();
                using (GraphicsPath clip = RoundRect(r, lr))
                {
                    g.SetClip(clip, CombineMode.Intersect);
                    // Top gloss: stronger white sheen fading down.
                    using (LinearGradientBrush gloss = new LinearGradientBrush(
                        new RectangleF(r.X, r.Y, r.Width, r.Height * 0.62f),
                        Color.FromArgb(IsDark ? 78 : 170, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), 90f))
                        g.FillRectangle(gloss, r.X, r.Y, r.Width, r.Height * 0.62f);
                    // Bottom inner reflection: accent-tinted light pooling at the base.
                    using (LinearGradientBrush under = new LinearGradientBrush(
                        new RectangleF(r.X, r.Bottom - r.Height * 0.42f, r.Width, r.Height * 0.42f),
                        Color.FromArgb(0, 255, 255, 255),
                        Color.FromArgb(IsDark ? 46 : 62, AccentLight), 90f))
                        g.FillRectangle(under, r.X, r.Bottom - r.Height * 0.42f, r.Width, r.Height * 0.42f);
                    // A angled specular sweep across the top-left corner.
                    using (SolidBrush sweep = new SolidBrush(Color.FromArgb(IsDark ? 26 : 54, 255, 255, 255)))
                    {
                        PointF[] band = new PointF[]
                        {
                            new PointF(r.X, r.Y + r.Height * 0.34f),
                            new PointF(r.X + r.Width * 0.52f, r.Y),
                            new PointF(r.X + r.Width * 0.74f, r.Y),
                            new PointF(r.X, r.Y + r.Height * 0.60f)
                        };
                        g.FillPolygon(sweep, band);
                    }
                    // Double rim: bright inner hairline + soft outer hairline.
                    using (Pen rim = new Pen(Color.FromArgb(IsDark ? 190 : 245, 255, 255, 255), Math.Max(1f, 1.5f * scale)))
                    using (GraphicsPath inner = RoundRect(new RectangleF(r.X + scale, r.Y + scale, r.Width - 2f * scale, r.Height - 2f * scale), lr))
                        g.DrawPath(rim, inner);
                    using (Pen rim2 = new Pen(Color.FromArgb(IsDark ? 90 : 130, Accent), Math.Max(1f, scale)))
                    using (GraphicsPath inner2 = RoundRect(new RectangleF(r.X + 2.5f * scale, r.Y + 2.5f * scale, r.Width - 5f * scale, r.Height - 5f * scale), lr))
                        g.DrawPath(rim2, inner2);
                }
                g.Restore(state);
                StrokeRound(g, r, lr, Color.FromArgb(IsDark ? 200 : 235, 255, 255, 255), Math.Max(1f, 1.2f * scale));
                return;
            }

            // Classic and frosted: soft shadow layers. Frosted adds a much denser,
            // brighter frost grain and a milky veiling gradient for obvious blur.
            if (style != "frosted" || IsDark)
            {
                FillRound(g, new RectangleF(r.X, r.Y + 2.2f * scale, r.Width, r.Height), radius, Color.FromArgb(IsDark ? 46 : 9, 22, 55, 58));
                FillRound(g, new RectangleF(r.X - 1f * scale, r.Y + 4f * scale, r.Width + 2f * scale, r.Height + 1f * scale), radius + 1f * scale, Color.FromArgb(IsDark ? 30 : 6, 22, 55, 58));
            }
            FillRoundGradient(g, r, radius, CardGradTop, CardGradBottom, 90f);
            if (style == "frosted")
            {
                GraphicsState state = g.Save();
                using (GraphicsPath clip = RoundRect(r, radius))
                {
                    g.SetClip(clip, CombineMode.Intersect);
                    // v2.4: milky veil — two soft frosted bands read as defocused glass.
                    using (LinearGradientBrush veil = new LinearGradientBrush(r,
                        Color.FromArgb(IsDark ? 66 : 96, 255, 255, 255),
                        Color.FromArgb(IsDark ? 30 : 52, 225, 245, 248), 45f))
                        g.FillRectangle(veil, r);
                    using (LinearGradientBrush topMist = new LinearGradientBrush(
                        new RectangleF(r.X, r.Y, r.Width, r.Height * 0.5f),
                        Color.FromArgb(IsDark ? 60 : 120, 255, 255, 255),
                        Color.FromArgb(0, 255, 255, 255), 90f))
                        g.FillRectangle(topMist, r.X, r.Y, r.Width, r.Height * 0.5f);
                    // Dense, deterministic frost grain (3x) with mixed light/dark speckle.
                    int seed = r.X.GetHashCode() ^ (r.Y.GetHashCode() * 397);
                    Random rnd = new Random(seed);
                    int grains = Math.Max(90, (int)(r.Width * r.Height / (480f * scale * scale)));
                    for (int i = 0; i < grains; i++)
                    {
                        float gx = r.X + (float)rnd.NextDouble() * r.Width;
                        float gy = r.Y + (float)rnd.NextDouble() * r.Height;
                        bool light = rnd.NextDouble() > 0.42;
                        int alpha = light ? (IsDark ? 34 : 66) : (IsDark ? 38 : 26);
                        float gs = Math.Max(1f, (float)rnd.NextDouble() * 1.8f * scale);
                        using (SolidBrush dot = new SolidBrush(light ? Color.FromArgb(alpha, 255, 255, 255) : Color.FromArgb(alpha, 40, 70, 80)))
                            g.FillRectangle(dot, gx, gy, gs, gs);
                    }
                    // Fine diagonal frost streaks for a brushed-glass finish.
                    using (Pen streak = new Pen(Color.FromArgb(IsDark ? 16 : 26, 255, 255, 255), Math.Max(1f, scale)))
                    {
                        for (float d = -r.Height; d < r.Width; d += 9f * scale)
                        {
                            g.DrawLine(streak, r.X + d, r.Bottom, r.X + d + r.Height, r.Y);
                        }
                    }
                    using (Pen rim = new Pen(Color.FromArgb(IsDark ? 120 : 200, 255, 255, 255), Math.Max(1f, 1.1f * scale)))
                    using (GraphicsPath inner = RoundRect(new RectangleF(r.X + scale, r.Y + scale, r.Width - 2f * scale, r.Height - 2f * scale), radius))
                        g.DrawPath(rim, inner);
                }
                g.Restore(state);
            }
            StrokeRound(g, r, radius, CardBorder, Math.Max(1f, scale));
        }

        /// <summary>Ambient backdrop for the content area; follows the selected UI style.</summary>
        public static void DrawBackdrop(Graphics g, RectangleF r, float scale)
        {
            if (Style == "minimal") return;
            if (Style == "endfield")
            {
                GraphicsState efState = g.Save();
                g.SetClip(r);
                float step = 44f * scale;
                using (Pen grid = new Pen(Color.FromArgb(12, 255, 255, 255), Math.Max(1f, scale)))
                {
                    for (float y = r.Y + step; y < r.Bottom; y += step) g.DrawLine(grid, r.X, y, r.Right, y);
                    for (float x = r.X + step; x < r.Right; x += step) g.DrawLine(grid, x, r.Y, x, r.Bottom);
                }
                using (SolidBrush glow = new SolidBrush(Color.FromArgb(18, Accent)))
                    g.FillEllipse(glow, r.Right - 300f * scale, r.Y - 150f * scale, 360f * scale, 300f * scale);
                g.Restore(efState);
                return;
            }
            GraphicsState state = g.Save();
            g.SetClip(r);
            if (Style == "liquid")
            {
                int a1 = IsDark ? 46 : 34;
                int a2 = IsDark ? 30 : 24;
                using (SolidBrush b1 = new SolidBrush(Color.FromArgb(a1, Accent)))
                using (SolidBrush b2 = new SolidBrush(Color.FromArgb(a2, AccentLight)))
                using (SolidBrush b3 = new SolidBrush(Color.FromArgb(IsDark ? 26 : 18, 255, 255, 255)))
                {
                    g.FillEllipse(b1, r.X + r.Width * 0.68f, r.Y - 120f * scale, 360f * scale, 360f * scale);
                    g.FillEllipse(b2, r.X + r.Width * 0.40f, r.Y + r.Height * 0.68f, 310f * scale, 310f * scale);
                    g.FillEllipse(b3, r.X + r.Width * 0.12f, r.Y + r.Height * 0.22f, 220f * scale, 220f * scale);
                }
            }
            else if (Style == "frosted")
            {
                using (LinearGradientBrush fog = new LinearGradientBrush(r,
                    Color.FromArgb(IsDark ? 44 : 30, Accent),
                    Color.FromArgb(IsDark ? 18 : 10, 255, 255, 255), 35f))
                {
                    g.FillRectangle(fog, r);
                }
                using (SolidBrush b1 = new SolidBrush(Color.FromArgb(IsDark ? 26 : 20, 255, 255, 255)))
                using (SolidBrush b2 = new SolidBrush(Color.FromArgb(IsDark ? 22 : 16, Accent)))
                {
                    g.FillEllipse(b1, r.X + r.Width * 0.58f, r.Y - 80f * scale, 420f * scale, 300f * scale);
                    g.FillEllipse(b2, r.X + r.Width * 0.30f, r.Y + r.Height * 0.55f, 360f * scale, 280f * scale);
                }
            }
            g.Restore(state);
        }

        public enum Align { Left = 0, Center = 1, Right = 2 }
        public enum VAlign { Top = 0, Middle = 1, Bottom = 2 }

        public static void Text(Graphics g, string text, Font font, Color color, RectangleF r, Align align, VAlign valign, bool ellipsis)
        {
            if (string.IsNullOrEmpty(text)) return;
            using (SolidBrush b = new SolidBrush(color))
            {
                g.DrawString(text, font, b, r, Formats[(int)align, (int)valign, ellipsis ? 1 : 0]);
            }
        }

        public static float MeasureWidth(Graphics g, string text, Font font)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            return g.MeasureString(text, font, 4096, Formats[0, 0, 0]).Width;
        }

        public static Color Blend(Color a, Color b, float t)
        {
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        public static void DrawGradientArc(Graphics g, float cx, float cy, float radius, float thickness, float startAngle, float sweepAngle, Color from, Color to)
        {
            if (sweepAngle <= 0.01f) return;
            if (sweepAngle > 359.9f) sweepAngle = 359.9f;
            int segments = Math.Max(2, (int)Math.Ceiling(sweepAngle / 2.2f));
            float step = sweepAngle / segments;
            Pen pen = new Pen(from, thickness);
            pen.StartCap = LineCap.Flat;
            pen.EndCap = LineCap.Flat;
            try
            {
                for (int i = 0; i < segments; i++)
                {
                    float t = (i + 0.5f) / segments;
                    pen.Color = Blend(from, to, t);
                    float a0 = startAngle + i * step;
                    float a1 = a0 + step + 0.35f;
                    g.DrawArc(pen, cx - radius, cy - radius, radius * 2f, radius * 2f, a0, a1 - a0);
                }
            }
            finally { pen.Dispose(); }

            float rCap = thickness / 2f;
            float sRad = startAngle * (float)Math.PI / 180f;
            float eRad = (startAngle + sweepAngle) * (float)Math.PI / 180f;
            using (SolidBrush sb = new SolidBrush(from))
                g.FillEllipse(sb, cx + (float)Math.Cos(sRad) * radius - rCap, cy + (float)Math.Sin(sRad) * radius - rCap, thickness, thickness);
            using (SolidBrush eb = new SolidBrush(to))
                g.FillEllipse(eb, cx + (float)Math.Cos(eRad) * radius - rCap, cy + (float)Math.Sin(eRad) * radius - rCap, thickness, thickness);
        }

        public static Color MixWithWhite(Color c, float amount)
        {
            return Blend(c, Color.White, amount);
        }
    }
}
