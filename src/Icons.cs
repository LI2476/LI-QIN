using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QingFengMem
{
    internal static class Icons
    {
        // v2.4: when the Endfield HUD style is active every icon switches to a
        // hard-edged, tactical glyph set with bracketed corners.
        public static bool Tactical = false;

        private static float W(RectangleF r) { return Math.Max(1.4f, r.Width * (Tactical ? 0.13f : 0.105f)); }

        private static Pen MakePen(RectangleF r, Color color)
        {
            Pen p = new Pen(color, W(r));
            if (Tactical)
            {
                p.StartCap = LineCap.Square;
                p.EndCap = LineCap.Square;
                p.LineJoin = LineJoin.Miter;
                p.MiterLimit = 3f;
            }
            else
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
            }
            return p;
        }

        /// <summary>HUD corner brackets drawn around any tactical glyph.</summary>
        private static void TacticalFrame(Graphics g, RectangleF r, Color color)
        {
            float w = Math.Max(1f, r.Width * 0.085f);
            float len = r.Width * 0.30f;
            using (Pen p = new Pen(color, w))
            {
                p.StartCap = LineCap.Square;
                p.EndCap = LineCap.Square;
                // top-left
                g.DrawLine(p, r.X, r.Y + len, r.X, r.Y);
                g.DrawLine(p, r.X, r.Y, r.X + len, r.Y);
                // bottom-right
                g.DrawLine(p, r.Right, r.Bottom - len, r.Right, r.Bottom);
                g.DrawLine(p, r.Right, r.Bottom, r.Right - len, r.Bottom);
            }
        }

        /// <summary>v2.4: hard-edged tactical glyphs used when the Endfield HUD is active.</summary>
        private static void TacticalGlyph(Graphics g, RectangleF r, Color color, int kind)
        {
            TacticalFrame(g, r, Color.FromArgb(150, color));
            float x = r.X + r.Width * 0.22f, y = r.Y + r.Height * 0.22f;
            float w = r.Width * 0.56f, h = r.Height * 0.56f;
            using (SolidBrush b = new SolidBrush(color))
            using (Pen p = new Pen(color, Math.Max(1.4f, r.Width * 0.1f)))
            {
                p.StartCap = LineCap.Square;
                p.EndCap = LineCap.Square;
                p.LineJoin = LineJoin.Miter;
                switch (kind)
                {
                    case 0: // Leaf -> angled data leaf: filled parallelogram + notch
                        g.FillPolygon(b, new PointF[] {
                            new PointF(x, y + h), new PointF(x + w * 0.2f, y),
                            new PointF(x + w, y), new PointF(x + w * 0.8f, h) });
                        break;
                    case 1: // Gauge -> target reticle
                        g.DrawRectangle(p, x, y, w, h);
                        g.DrawLine(p, x + w / 2f, y, x + w / 2f, y + h);
                        g.DrawLine(p, x, y + h / 2f, x + w, y + h / 2f);
                        g.FillRectangle(b, x + w * 0.38f, y + h * 0.38f, w * 0.24f, h * 0.24f);
                        break;
                    case 2: // Shield -> chevron plate
                        g.FillPolygon(b, new PointF[] {
                            new PointF(x + w / 2f, y), new PointF(x + w, y + h * 0.28f),
                            new PointF(x + w * 0.82f, y + h * 0.78f), new PointF(x + w / 2f, y + h),
                            new PointF(x + w * 0.18f, y + h * 0.78f), new PointF(x, y + h * 0.28f) });
                        break;
                    case 3: // Sliders -> stacked bars with ticks
                        for (int i = 0; i < 3; i++)
                        {
                            float yy = y + h * (0.16f + i * 0.3f);
                            g.DrawLine(p, x, yy, x + w, yy);
                            g.FillRectangle(b, x + w * (0.3f + i * 0.2f) - w * 0.06f, yy - h * 0.09f, w * 0.12f, h * 0.18f);
                        }
                        break;
                    case 4: // Wind -> angled stripes
                        for (int i = 0; i < 3; i++)
                        {
                            float yy = y + h * (0.22f + i * 0.28f);
                            g.DrawLine(p, x, yy + h * 0.1f, x + w * (0.9f - i * 0.18f), yy - h * 0.06f);
                        }
                        break;
                    case 5: // Lock -> square shackle
                        g.DrawRectangle(p, x + w * 0.14f, y, w * 0.72f, h * 0.62f);
                        g.FillRectangle(b, x + w * 0.08f, y + h * 0.5f, w * 0.84f, h * 0.5f);
                        break;
                    case 6: // Bolt -> filled chevron
                        g.FillPolygon(b, new PointF[] {
                            new PointF(x + w * 0.55f, y), new PointF(x + w * 0.1f, y + h * 0.56f),
                            new PointF(x + w * 0.46f, y + h * 0.56f), new PointF(x + w * 0.38f, y + h),
                            new PointF(x + w * 0.9f, y + h * 0.4f), new PointF(x + w * 0.54f, y + h * 0.4f) });
                        break;
                    case 7: // List -> rows with leading blocks
                        for (int i = 0; i < 3; i++)
                        {
                            float yy = y + h * (0.14f + i * 0.3f);
                            g.FillRectangle(b, x, yy, w * 0.18f, h * 0.16f);
                            g.DrawLine(p, x + w * 0.28f, yy + h * 0.08f, x + w, yy + h * 0.08f);
                        }
                        break;
                    case 8: // Window -> framed pane
                        g.DrawRectangle(p, x, y, w, h);
                        g.DrawLine(p, x, y + h * 0.28f, x + w, y + h * 0.28f);
                        g.DrawLine(p, x + w * 0.28f, y + h * 0.28f, x + w * 0.28f, y + h);
                        break;
                    case 9: // Check -> bold tick
                        g.DrawLine(p, x, y + h * 0.55f, x + w * 0.42f, y + h);
                        g.DrawLine(p, x + w * 0.42f, y + h, x + w, y);
                        break;
                    case 10: // Close -> X
                        g.DrawLine(p, x, y, x + w, y + h);
                        g.DrawLine(p, x + w, y, x, y + h);
                        break;
                    case 11: // Minus -> bar
                        g.FillRectangle(b, x, y + h * 0.42f, w, h * 0.16f);
                        break;
                    case 12: // Plus -> cross
                        g.FillRectangle(b, x + w * 0.42f, y, w * 0.16f, h);
                        g.FillRectangle(b, x, y + h * 0.42f, w, h * 0.16f);
                        break;
                    case 13: // ArrowRight -> chevron
                        g.DrawLine(p, x, y, x + w, y + h / 2f);
                        g.DrawLine(p, x + w, y + h / 2f, x, y + h);
                        break;
                    case 14: // Clock -> clipped circle + hand
                        g.DrawRectangle(p, x + w * 0.08f, y + w * 0.08f, w * 0.84f, h * 0.84f);
                        g.DrawLine(p, x + w / 2f, y + h / 2f, x + w / 2f, y + h * 0.18f);
                        g.DrawLine(p, x + w / 2f, y + h / 2f, x + w * 0.76f, y + h / 2f);
                        break;
                }
            }
        }

        public static void Leaf(Graphics g, RectangleF r, Color fill, Color vein)
        {
            if (Tactical) { TacticalGlyph(g, r, fill, 0); return; }
            using (GraphicsPath leaf = new GraphicsPath())
            {
                leaf.StartFigure();
                leaf.AddBezier(r.X + r.Width * 0.10f, r.Y + r.Height * 0.88f,
                    r.X + r.Width * 0.08f, r.Y + r.Height * 0.46f,
                    r.X + r.Width * 0.34f, r.Y + r.Height * 0.14f,
                    r.X + r.Width * 0.94f, r.Y + r.Height * 0.08f);
                leaf.AddBezier(r.X + r.Width * 0.97f, r.Y + r.Height * 0.60f,
                    r.X + r.Width * 0.66f, r.Y + r.Height * 0.93f,
                    r.X + r.Width * 0.20f, r.Y + r.Height * 0.93f,
                    r.X + r.Width * 0.10f, r.Y + r.Height * 0.88f);
                leaf.CloseFigure();
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, leaf);
            }
            float vw = Math.Max(1.3f, r.Width * 0.075f);
            using (Pen p = new Pen(vein, vw))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                g.DrawBezier(p,
                    r.X + r.Width * 0.22f, r.Y + r.Height * 0.84f,
                    r.X + r.Width * 0.38f, r.Y + r.Height * 0.62f,
                    r.X + r.Width * 0.54f, r.Y + r.Height * 0.40f,
                    r.X + r.Width * 0.74f, r.Y + r.Height * 0.24f);
                g.DrawBezier(p,
                    r.X + r.Width * 0.44f, r.Y + r.Height * 0.62f,
                    r.X + r.Width * 0.41f, r.Y + r.Height * 0.52f,
                    r.X + r.Width * 0.42f, r.Y + r.Height * 0.43f,
                    r.X + r.Width * 0.47f, r.Y + r.Height * 0.35f);
                g.DrawBezier(p,
                    r.X + r.Width * 0.57f, r.Y + r.Height * 0.48f,
                    r.X + r.Width * 0.65f, r.Y + r.Height * 0.46f,
                    r.X + r.Width * 0.72f, r.Y + r.Height * 0.42f,
                    r.X + r.Width * 0.78f, r.Y + r.Height * 0.36f);
            }
        }

        public static void Gauge(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 1); return; }
            using (Pen p = MakePen(r, color))
            {
                g.DrawArc(p, r.X + r.Width * 0.08f, r.Y + r.Height * 0.12f,
                    r.Width * 0.84f, r.Height * 0.84f, 150f, 240f);
                g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.55f,
                    r.X + r.Width * 0.7f, r.Y + r.Height * 0.34f);
            }
            using (SolidBrush b = new SolidBrush(color))
                g.FillEllipse(b, r.X + r.Width * 0.42f, r.Y + r.Height * 0.47f, r.Width * 0.16f, r.Height * 0.16f);
        }

        public static void Shield(Graphics g, RectangleF r, Color color, bool withCheck)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 2); return; }
            float x = r.X, y = r.Y, w = r.Width, h = r.Height;
            using (GraphicsPath p = new GraphicsPath())
            {
                p.StartFigure();
                p.AddBezier(x + w * 0.50f, y + h * 0.06f, x + w * 0.64f, y + h * 0.18f, x + w * 0.78f, y + h * 0.18f, x + w * 0.86f, y + h * 0.22f);
                p.AddLine(x + w * 0.86f, y + h * 0.22f, x + w * 0.86f, y + h * 0.50f);
                p.AddBezier(x + w * 0.86f, y + h * 0.50f, x + w * 0.86f, y + h * 0.72f, x + w * 0.68f, y + h * 0.86f, x + w * 0.50f, y + h * 0.94f);
                p.AddBezier(x + w * 0.50f, y + h * 0.94f, x + w * 0.32f, y + h * 0.86f, x + w * 0.14f, y + h * 0.72f, x + w * 0.14f, y + h * 0.50f);
                p.AddLine(x + w * 0.14f, y + h * 0.50f, x + w * 0.14f, y + h * 0.22f);
                p.AddBezier(x + w * 0.14f, y + h * 0.22f, x + w * 0.22f, y + h * 0.18f, x + w * 0.36f, y + h * 0.18f, x + w * 0.50f, y + h * 0.06f);
                p.CloseFigure();
                using (Pen pen = MakePen(r, color)) g.DrawPath(pen, p);
            }
            if (withCheck)
            {
                using (Pen p = MakePen(r, color))
                {
                    p.Width = Math.Max(1.3f, r.Width * 0.085f);
                    g.DrawLines(p, new PointF[]
                    {
                        new PointF(r.X + r.Width * 0.33f, r.Y + r.Height * 0.5f),
                        new PointF(r.X + r.Width * 0.46f, r.Y + r.Height * 0.63f),
                        new PointF(r.X + r.Width * 0.68f, r.Y + r.Height * 0.39f)
                    });
                }
            }
        }

        public static void Sliders(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 3); return; }
            using (Pen p = MakePen(r, color))
            using (SolidBrush b = new SolidBrush(color))
            {
                float x0 = r.X + r.Width * 0.12f, x1 = r.X + r.Width * 0.88f;
                float y1 = r.Y + r.Height * 0.27f, y2 = r.Y + r.Height * 0.52f, y3 = r.Y + r.Height * 0.77f;
                g.DrawLine(p, x0, y1, x1, y1);
                g.DrawLine(p, x0, y2, x1, y2);
                g.DrawLine(p, x0, y3, x1, y3);
                float d = r.Width * 0.24f;
                float off = d / 2f;
                g.FillEllipse(b, x0 + r.Width * 0.18f - off, y1 - off, d, d);
                g.FillEllipse(b, x0 + r.Width * 0.56f - off, y2 - off, d, d);
                g.FillEllipse(b, x0 + r.Width * 0.30f - off, y3 - off, d, d);
            }
        }

        public static void Wind(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 4); return; }
            using (Pen p = MakePen(r, color))
            {
                float x0 = r.X + r.Width * 0.10f, x1 = r.X + r.Width * 0.90f;
                float y1 = r.Y + r.Height * 0.32f, y2 = r.Y + r.Height * 0.56f, y3 = r.Y + r.Height * 0.80f;
                g.DrawBezier(p, x0, y1, r.X + r.Width * 0.4f, y1 - r.Height * 0.12f,
                    r.X + r.Width * 0.68f, y1 - r.Height * 0.06f, r.X + r.Width * 0.66f, y1 + r.Height * 0.08f);
                g.DrawLine(p, x0, y2, x1, y2);
                g.DrawBezier(p, x0 + r.Width * 0.12f, y3, r.X + r.Width * 0.42f, y3 + r.Height * 0.1f,
                    r.X + r.Width * 0.62f, y3 + r.Height * 0.06f, r.X + r.Width * 0.62f, y3 - r.Height * 0.07f);
            }
        }

        public static void Lock(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 5); return; }
            using (Pen p = MakePen(r, color))
            {
                g.DrawArc(p, r.X + r.Width * 0.27f, r.Y + r.Height * 0.08f, r.Width * 0.46f, r.Height * 0.52f, 180f, 180f);
                RectangleF body = new RectangleF(r.X + r.Width * 0.16f, r.Y + r.Height * 0.44f, r.Width * 0.68f, r.Height * 0.46f);
                using (GraphicsPath path = UiTheme.RoundRect(body, r.Width * 0.11f))
                    g.DrawPath(p, path);
            }
            using (SolidBrush b = new SolidBrush(color))
                g.FillEllipse(b, r.X + r.Width * 0.44f, r.Y + r.Height * 0.58f, r.Width * 0.12f, r.Width * 0.12f);
        }

        public static void Bolt(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 6); return; }
            PointF[] pts = new PointF[]
            {
                new PointF(r.X + r.Width * 0.58f, r.Y + r.Height * 0.06f),
                new PointF(r.X + r.Width * 0.24f, r.Y + r.Height * 0.56f),
                new PointF(r.X + r.Width * 0.47f, r.Y + r.Height * 0.56f),
                new PointF(r.X + r.Width * 0.40f, r.Y + r.Height * 0.94f),
                new PointF(r.X + r.Width * 0.78f, r.Y + r.Height * 0.42f),
                new PointF(r.X + r.Width * 0.54f, r.Y + r.Height * 0.42f)
            };
            using (SolidBrush b = new SolidBrush(color)) g.FillPolygon(b, pts);
        }

        public static void ListIcon(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 7); return; }
            using (Pen p = MakePen(r, color))
            using (SolidBrush b = new SolidBrush(color))
            {
                float x0 = r.X + r.Width * 0.36f, x1 = r.X + r.Width * 0.88f;
                float[] ys = new float[] { 0.24f, 0.5f, 0.76f };
                for (int i = 0; i < ys.Length; i++)
                {
                    float y = r.Y + r.Height * ys[i];
                    g.DrawLine(p, x0, y, x1, y);
                    g.FillEllipse(b, r.X + r.Width * 0.12f, y - r.Width * 0.07f, r.Width * 0.14f, r.Width * 0.14f);
                }
            }
        }

        public static void Window(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 8); return; }
            using (Pen p = MakePen(r, color))
            {
                RectangleF w = new RectangleF(r.X + r.Width * 0.1f, r.Y + r.Height * 0.16f, r.Width * 0.8f, r.Height * 0.68f);
                using (GraphicsPath path = UiTheme.RoundRect(w, r.Width * 0.1f)) g.DrawPath(p, path);
                g.DrawLine(p, w.X, w.Y + w.Height * 0.27f, w.Right, w.Y + w.Height * 0.27f);
            }
            using (SolidBrush b = new SolidBrush(color))
                g.FillEllipse(b, r.X + r.Width * 0.28f, r.Y + r.Height * 0.28f, r.Width * 0.09f, r.Width * 0.09f);
        }

        public static void Check(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 9); return; }
            using (Pen p = MakePen(r, color))
            {
                g.DrawLines(p, new PointF[]
                {
                    new PointF(r.X + r.Width * 0.16f, r.Y + r.Height * 0.52f),
                    new PointF(r.X + r.Width * 0.42f, r.Y + r.Height * 0.76f),
                    new PointF(r.X + r.Width * 0.84f, r.Y + r.Height * 0.26f)
                });
            }
        }

        public static void Close(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 10); return; }
            using (Pen p = new Pen(color, Math.Max(1.6f, r.Width * 0.11f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, r.X + r.Width * 0.22f, r.Y + r.Height * 0.22f, r.Right - r.Width * 0.22f, r.Bottom - r.Height * 0.22f);
                g.DrawLine(p, r.Right - r.Width * 0.22f, r.Y + r.Height * 0.22f, r.X + r.Width * 0.22f, r.Bottom - r.Height * 0.22f);
            }
        }

        public static void Minus(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 11); return; }
            using (Pen p = new Pen(color, Math.Max(1.6f, r.Width * 0.11f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, r.X + r.Width * 0.2f, r.Y + r.Height * 0.5f, r.Right - r.Width * 0.2f, r.Y + r.Height * 0.5f);
            }
        }

        public static void Plus(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 12); return; }
            using (Pen p = new Pen(color, Math.Max(1.5f, r.Width * 0.12f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                float cx = r.X + r.Width * 0.5f, cy = r.Y + r.Height * 0.5f;
                float a = r.Width * 0.28f;
                g.DrawLine(p, cx - a, cy, cx + a, cy);
                g.DrawLine(p, cx, cy - a, cx, cy + a);
            }
        }

        public static void ArrowRight(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 13); return; }
            using (Pen p = new Pen(color, Math.Max(1.4f, r.Width * 0.12f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                float cy = r.Y + r.Height * 0.5f;
                g.DrawLine(p, r.X + r.Width * 0.2f, cy, r.X + r.Width * 0.8f, cy);
                g.DrawLines(p, new PointF[]
                {
                    new PointF(r.X + r.Width * 0.55f, r.Y + r.Height * 0.25f),
                    new PointF(r.X + r.Width * 0.8f, cy),
                    new PointF(r.X + r.Width * 0.55f, r.Y + r.Height * 0.75f)
                });
            }
        }

        public static void Clock(Graphics g, RectangleF r, Color color)
        {
            if (Tactical) { TacticalGlyph(g, r, color, 14); return; }
            using (Pen p = MakePen(r, color))
            {
                g.DrawEllipse(p, r.X + r.Width * 0.1f, r.Y + r.Height * 0.1f, r.Width * 0.8f, r.Height * 0.8f);
                g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.28f, r.X + r.Width * 0.5f, r.Y + r.Height * 0.52f);
                g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.52f, r.X + r.Width * 0.68f, r.Y + r.Height * 0.62f);
            }
        }
    }
}
