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

        public static readonly Color Background = Color.FromArgb(244, 247, 249);
        public static readonly Color SidebarTop = Color.FromArgb(12, 47, 44);
        public static readonly Color SidebarBottom = Color.FromArgb(9, 57, 51);
        public static readonly Color Card = Color.White;
        public static readonly Color CardBorder = Color.FromArgb(228, 236, 239);
        public static readonly Color Ink = Color.FromArgb(16, 40, 45);
        public static readonly Color TextSecondary = Color.FromArgb(92, 113, 122);
        public static readonly Color TextMuted = Color.FromArgb(140, 158, 166);
        public static readonly Color Accent = Color.FromArgb(14, 164, 127);
        public static readonly Color AccentHover = Color.FromArgb(12, 148, 115);
        public static readonly Color AccentPressed = Color.FromArgb(10, 127, 99);
        public static readonly Color AccentDark = Color.FromArgb(11, 107, 87);
        public static readonly Color AccentSoft = Color.FromArgb(231, 247, 242);
        public static readonly Color AccentLight = Color.FromArgb(72, 214, 175);
        public static readonly Color Teal = Color.FromArgb(45, 212, 191);
        public static readonly Color Danger = Color.FromArgb(220, 68, 74);
        public static readonly Color DangerSoft = Color.FromArgb(253, 236, 236);
        public static readonly Color Warning = Color.FromArgb(232, 145, 20);
        public static readonly Color Track = Color.FromArgb(233, 240, 243);
        public static readonly Color InputBg = Color.FromArgb(245, 248, 250);
        public static readonly Color InputBorder = Color.FromArgb(224, 233, 237);
        public static readonly Color RowHover = Color.FromArgb(247, 251, 251);
        public static readonly Color Divider = Color.FromArgb(237, 242, 245);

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
            // Verify the requested family exists; GDI+ silently substitutes otherwise.
            if (!numeric && !string.Equals(f.Name, family, StringComparison.OrdinalIgnoreCase))
            {
                f.Dispose();
                try { f = new Font("Microsoft YaHei", points, style, GraphicsUnit.Point); }
                catch { f = new Font(SystemFonts.DefaultFont.FontFamily, points, style, GraphicsUnit.Point); }
            }
            FontCache[key] = f;
            return f;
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
            // Two soft layers make the cards lift gently off the background.
            FillRound(g, new RectangleF(r.X, r.Y + 2.2f * scale, r.Width, r.Height), radius, Color.FromArgb(9, 22, 55, 58));
            FillRound(g, new RectangleF(r.X - 1f * scale, r.Y + 4f * scale, r.Width + 2f * scale, r.Height + 1f * scale), radius + 1f * scale, Color.FromArgb(6, 22, 55, 58));
            FillRound(g, r, radius, Card);
            StrokeRound(g, r, radius, CardBorder, Math.Max(1f, 1f * scale));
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

        /// <summary>Draws a clockwise gradient arc using GDI+ angles (0 = 3 o'clock, -90 = 12 o'clock).</summary>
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

            // Round caps.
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
