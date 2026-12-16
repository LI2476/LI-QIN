using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace QingFengMem
{
    internal static class Icons
    {
        private static float W(RectangleF r) { return Math.Max(1.4f, r.Width * 0.105f); }

        private static Pen MakePen(RectangleF r, Color color)
        {
            Pen p = new Pen(color, W(r));
            p.StartCap = LineCap.Round;
            p.EndCap = LineCap.Round;
            p.LineJoin = LineJoin.Round;
            return p;
        }

        public static void Leaf(Graphics g, RectangleF r, Color fill, Color vein)
        {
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
            using (Pen p = new Pen(color, Math.Max(1.6f, r.Width * 0.11f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, r.X + r.Width * 0.22f, r.Y + r.Height * 0.22f, r.Right - r.Width * 0.22f, r.Bottom - r.Height * 0.22f);
                g.DrawLine(p, r.Right - r.Width * 0.22f, r.Y + r.Height * 0.22f, r.X + r.Width * 0.22f, r.Bottom - r.Height * 0.22f);
            }
        }

        public static void Minus(Graphics g, RectangleF r, Color color)
        {
            using (Pen p = new Pen(color, Math.Max(1.6f, r.Width * 0.11f)))
            {
                p.StartCap = LineCap.Round; p.EndCap = LineCap.Round;
                g.DrawLine(p, r.X + r.Width * 0.2f, r.Y + r.Height * 0.5f, r.Right - r.Width * 0.2f, r.Y + r.Height * 0.5f);
            }
        }

        public static void Plus(Graphics g, RectangleF r, Color color)
        {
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
            using (Pen p = MakePen(r, color))
            {
                g.DrawEllipse(p, r.X + r.Width * 0.1f, r.Y + r.Height * 0.1f, r.Width * 0.8f, r.Height * 0.8f);
                g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.28f, r.X + r.Width * 0.5f, r.Y + r.Height * 0.52f);
                g.DrawLine(p, r.X + r.Width * 0.5f, r.Y + r.Height * 0.52f, r.X + r.Width * 0.68f, r.Y + r.Height * 0.62f);
            }
        }
    }
}
