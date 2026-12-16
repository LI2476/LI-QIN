using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

internal static class IconGen
{
    private static GraphicsPath RoundRect(RectangleF r, float radius)
    {
        float d = radius * 2f;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        GraphicsPath p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void FillRound(Graphics g, RectangleF r, float radius, Color color)
    {
        using (GraphicsPath p = RoundRect(r, radius))
        using (SolidBrush b = new SolidBrush(color))
            g.FillPath(b, p);
    }

    private static void FillRoundGradient(Graphics g, RectangleF r, float radius, Color from, Color to, float angle)
    {
        using (GraphicsPath p = RoundRect(r, radius))
        using (LinearGradientBrush b = new LinearGradientBrush(r, from, to, angle))
            g.FillPath(b, p);
    }

    private static Font MakeFont(string family, float pixelSize, FontStyle style)
    {
        try
        {
            return new Font(family, pixelSize, style, GraphicsUnit.Pixel);
        }
        catch
        {
            return new Font(FontFamily.GenericSansSerif, pixelSize, style, GraphicsUnit.Pixel);
        }
    }

    /// <summary>
    /// LI清 icon: teal rounded tile, a white RAM stick with gold contacts and a
    /// bold teal "清" fused into its body, plus a warm amber "LI" badge top-left.
    /// </summary>
    private static Bitmap Render(int size)
    {
        int big = 1024;
        using (Bitmap canvas = new Bitmap(big, big, PixelFormat.Format32bppArgb))
        using (Graphics g = Graphics.FromImage(canvas))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.Clear(Color.Transparent);

            float s = big / 256f;
            RectangleF tile = new RectangleF(10 * s, 10 * s, 236 * s, 236 * s);

            // Base tile.
            using (GraphicsPath rr = RoundRect(tile, 58 * s))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(tile, Color.FromArgb(255, 30, 196, 163), Color.FromArgb(255, 7, 105, 97), 55f))
                    g.FillPath(bg, rr);

                // Soft top highlight.
                using (GraphicsPath hi = RoundRect(new RectangleF(tile.X + 4 * s, tile.Y + 4 * s, tile.Width - 8 * s, tile.Height * 0.46f), 52 * s))
                using (LinearGradientBrush hb = new LinearGradientBrush(new RectangleF(tile.X, tile.Y, tile.Width, tile.Height * 0.48f), Color.FromArgb(40, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90f))
                    g.FillPath(hb, hi);

                g.SetClip(rr);

                // Decorative clean bubbles.
                using (SolidBrush bubble = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                {
                    g.FillEllipse(bubble, 188 * s, 168 * s, 28 * s, 28 * s);
                    g.FillEllipse(bubble, 210 * s, 130 * s, 14 * s, 14 * s);
                }

                // ---- RAM module, slightly tilted for a friendlier silhouette ----
                GraphicsState boardState = g.Save();
                g.TranslateTransform(128 * s, 134 * s);
                g.RotateTransform(-7f);
                g.TranslateTransform(-128 * s, -134 * s);

                RectangleF board = new RectangleF(32 * s, 92 * s, 192 * s, 84 * s);
                // Drop shadow.
                FillRound(g, new RectangleF(board.X + 2 * s, board.Y + 6 * s, board.Width, board.Height), 14 * s, Color.FromArgb(45, 0, 38, 34));
                // PCB body (soft white with a mint tint).
                using (GraphicsPath bp = RoundRect(board, 14 * s))
                using (LinearGradientBrush bb = new LinearGradientBrush(board, Color.FromArgb(255, 255, 255, 255), Color.FromArgb(255, 222, 249, 243), 90f))
                    g.FillPath(bb, bp);
                // Thin board edge.
                using (GraphicsPath bp = RoundRect(board, 14 * s))
                using (Pen edge = new Pen(Color.FromArgb(120, 11, 140, 120), 1.6f * s))
                    g.DrawPath(edge, bp);

                // Gold contacts along the bottom (RAM pins), with a keying gap in the middle.
                for (int i = 0; i < 6; i++)
                {
                    float x1 = (52f + i * 11.4f) * s;
                    float x2 = (139f + i * 11.4f) * s;
                    FillRound(g, new RectangleF(x1, 168 * s, 7.6f * s, 18 * s), 2.6f * s, Color.FromArgb(255, 255, 208, 84));
                    FillRound(g, new RectangleF(x2, 168 * s, 7.6f * s, 18 * s), 2.6f * s, Color.FromArgb(255, 255, 208, 84));
                }
                // Darker pin ends for depth.
                using (SolidBrush pinShade = new SolidBrush(Color.FromArgb(120, 176, 108, 12)))
                {
                    for (int i = 0; i < 6; i++)
                    {
                        float x1 = (52f + i * 11.4f) * s;
                        float x2 = (139f + i * 11.4f) * s;
                        g.FillRectangle(pinShade, x1, 183 * s, 7.6f * s, 3 * s);
                        g.FillRectangle(pinShade, x2, 183 * s, 7.6f * s, 3 * s);
                    }
                }

                // Small memory chips on both sides.
                FillRound(g, new RectangleF(43 * s, 108 * s, 17 * s, 26 * s), 3 * s, Color.FromArgb(255, 12, 89, 80));
                FillRound(g, new RectangleF(196 * s, 108 * s, 17 * s, 26 * s), 3 * s, Color.FromArgb(255, 12, 89, 80));
                using (SolidBrush leg = new SolidBrush(Color.FromArgb(255, 244, 190, 72)))
                {
                    for (int j = 0; j < 4; j++)
                    {
                        g.FillRectangle(leg, 45 * s, (110 + j * 6) * s, 2.4f * s, 2.2f * s);
                        g.FillRectangle(leg, 198 * s, (110 + j * 6) * s, 2.4f * s, 2.2f * s);
                    }
                }

                // The character 清, fused onto the RAM body.
                using (Font qing = MakeFont("Microsoft YaHei", 70 * s, FontStyle.Bold))
                using (SolidBrush ink = new SolidBrush(Color.FromArgb(255, 8, 99, 88)))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    sf.FormatFlags = StringFormatFlags.NoWrap;
                    // Slightly above the pin row.
                    g.DrawString("清", qing, ink, new RectangleF(80 * s, 95 * s, 96 * s, 76 * s), sf);
                    sf.Dispose();
                }

                g.Restore(boardState);

                // ---- Warm amber "LI" badge in the top-left corner ----
                RectangleF badge = new RectangleF(22 * s, 20 * s, 84 * s, 44 * s);
                FillRound(g, new RectangleF(badge.X + 1.5f * s, badge.Y + 4 * s, badge.Width, badge.Height), 22 * s, Color.FromArgb(42, 0, 45, 38));
                FillRoundGradient(g, badge, 22 * s, Color.FromArgb(255, 255, 202, 86), Color.FromArgb(255, 240, 137, 28), 60f);
                using (Pen shine = new Pen(Color.FromArgb(80, 255, 255, 255), 1.5f * s))
                using (GraphicsPath bp = RoundRect(badge, 22 * s))
                    g.DrawPath(shine, bp);
                using (Font liFont = MakeFont("Segoe UI", 28 * s, FontStyle.Bold))
                using (SolidBrush white = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    sf.FormatFlags = StringFormatFlags.NoWrap;
                    g.DrawString("LI", liFont, white, badge, sf);
                    sf.Dispose();
                }

                // Tiny white sparkle near the lower-right for a clean, fresh feel.
                using (SolidBrush sp = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
                {
                    g.FillEllipse(sp, 206 * s, 208 * s, 9 * s, 9 * s);
                    g.FillEllipse(sp, 190 * s, 220 * s, 5 * s, 5 * s);
                }
            }

            Bitmap output = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics og = Graphics.FromImage(output))
            {
                og.InterpolationMode = InterpolationMode.HighQualityBicubic;
                og.SmoothingMode = SmoothingMode.HighQuality;
                og.PixelOffsetMode = PixelOffsetMode.HighQuality;
                og.Clear(Color.Transparent);
                og.DrawImage(canvas, new Rectangle(0, 0, size, size), new Rectangle(0, 0, big, big), GraphicsUnit.Pixel);
            }
            return output;
        }
    }

    private static void WriteIco(string path, int[] sizes)
    {
        List<byte[]> pngs = new List<byte[]>();
        foreach (int size in sizes)
        {
            using (Bitmap bmp = Render(size))
            using (MemoryStream ms = new MemoryStream())
            {
                bmp.Save(ms, ImageFormat.Png);
                pngs.Add(ms.ToArray());
            }
        }

        using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            bw.Write((short)0);
            bw.Write((short)1);
            bw.Write((short)sizes.Length);
            int offset = 6 + 16 * sizes.Length;
            for (int i = 0; i < sizes.Length; i++)
            {
                byte dim = (byte)(sizes[i] >= 256 ? 0 : sizes[i]);
                bw.Write(dim);
                bw.Write(dim);
                bw.Write((byte)0);
                bw.Write((byte)0);
                bw.Write((short)1);
                bw.Write((short)32);
                bw.Write(pngs[i].Length);
                bw.Write(offset);
                offset += pngs[i].Length;
            }
            for (int i = 0; i < pngs.Count; i++) bw.Write(pngs[i]);
        }
    }

    private static int Main(string[] args)
    {
        try { return Run(args); }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR: " + ex.GetType().FullName + ": " + ex.Message);
            Console.WriteLine(ex.StackTrace);
            return 2;
        }
    }

    private static int Run(string[] args)
    {
        string dir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(dir);
        int[] sizes = new int[] { 16, 20, 24, 32, 40, 48, 64, 128, 256 };
        WriteIco(Path.Combine(dir, "app.ico"), sizes);
        using (Bitmap preview = Render(512))
        {
            preview.Save(Path.Combine(dir, "preview-512.png"), ImageFormat.Png);
        }
        using (Bitmap preview = Render(256))
        {
            preview.Save(Path.Combine(dir, "app-256.png"), ImageFormat.Png);
        }
        Console.WriteLine("Icon generated: " + Path.Combine(dir, "app.ico"));
        return 0;
    }
}
