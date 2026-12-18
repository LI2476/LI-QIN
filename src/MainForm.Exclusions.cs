using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace QingFengMem
{
    internal sealed partial class MainForm
    {
        private sealed class RunningRow
        {
            public bool IsGroup;
            public string Name = "";
            public string GroupKey = "";
            public int Pid;
            public long WorkingSetBytes;
            public int ProcessCount;
            public ProcessCategory Category;
            public bool HasVisibleWindow;
            public bool IsProtected;
            public bool IsExcluded;
            public bool Expanded;
            public string ExecutablePath = "";
        }

        private static readonly Color[] BadgeBg = new Color[]
        {
            Color.FromArgb(232, 241, 255), Color.FromArgb(232, 247, 241), Color.FromArgb(255, 243, 230),
            Color.FromArgb(241, 237, 255), Color.FromArgb(253, 235, 236), Color.FromArgb(230, 246, 248)
        };
        private static readonly Color[] BadgeFg = new Color[]
        {
            Color.FromArgb(59, 111, 216), Color.FromArgb(11, 128, 103), Color.FromArgb(194, 106, 18),
            Color.FromArgb(109, 79, 209), Color.FromArgb(194, 59, 69), Color.FromArgb(20, 125, 138)
        };

        private void PaintExclusions(Graphics g)
        {
            // Left card: manual exclusions.
            RectangleF left = R(224, 108, 380, 476);
            UiTheme.DrawCard(g, left, S(18), scale);
            UiTheme.Text(g, Loc.T("已排除的程序", "Excluded programs"), UiTheme.Font(10.5f, FontStyle.Bold), UiTheme.Ink,
                R(248, 124, 240, 24), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            if (config.Exclusions.Count > 0)
            {
                string cnt = config.Exclusions.Count.ToString();
                float cw = Math.Max(30f, 18f + cnt.Length * 7f);
                RectangleF pill = R(580 - cw, 126, cw, 21);
                UiTheme.FillRound(g, pill, S(10.5f), UiTheme.AccentSoft);
                UiTheme.Text(g, cnt, UiTheme.Number(8.3f, FontStyle.Bold), UiTheme.AccentDark,
                    pill, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
            UiTheme.Text(g, Loc.T("加入名单后，这些程序永远不会被清理。", "Programs listed here are never trimmed or closed."), UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 147, 332, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            // Input field background (the actual TextBox is a child control positioned above it).
            bool inputFocused = exInput != null && exInput.Focused;
            RectangleF field = R(248, 172, 258, 40);
            UiTheme.FillRound(g, field, S(10), UiTheme.InputBg);
            UiTheme.StrokeRound(g, field, S(10), inputFocused ? UiTheme.Accent : UiTheme.InputBorder, Math.Max(1f, S(inputFocused ? 1.5f : 1f)));

            RectangleF addBtn = R(516, 172, 64, 40);
            bool addHover = IsHover("ex.add");
            bool addPressed = IsPressed("ex.add");
            UiTheme.FillRound(g, addBtn, S(10), addPressed ? UiTheme.AccentPressed : (addHover ? UiTheme.AccentHover : UiTheme.Accent));
            UiTheme.Text(g, Loc.T("添加", "Add"), UiTheme.Font(9.2f, FontStyle.Bold), UiTheme.OnAccent, addBtn,
                UiTheme.Align.Center, UiTheme.VAlign.Middle, false);

            UiTheme.Text(g, Loc.T("程序名", "Program"), UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(252, 230, 120, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("操作", "Action"), UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(500, 230, 72, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);

            // Clip list so rows never spill out of their region.
            GraphicsState state = g.Save();
            g.SetClip(new RectangleF(S(248), S(ExListTop), S(332), S(ExVisibleRows * ExRowHeight - 2)));
            if (config.Exclusions.Count == 0)
            {
                g.Restore(state);
                DrawExclusionEmptyState(g);
            }
            else
            {
                for (int row = 0; row < ExVisibleRows; row++)
                {
                    int idx = exScroll + row;
                    if (idx >= config.Exclusions.Count) break;
                    float y = ExListTop + row * ExRowHeight;
                    string name = config.Exclusions[idx];
                    RectangleF rowRect = R(248, y, 332, 42);
                    UiTheme.FillRound(g, rowRect, S(10), UiTheme.RowBg);
                    DrawAppIcon(g, 256, y + 7, 28, name, "");

                    UiTheme.Text(g, name, UiTheme.Font(9.3f, FontStyle.Bold), UiTheme.Ink,
                        R(292, y + 4, 222, 20), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
                    UiTheme.Text(g, Loc.T("清理时自动跳过", "Skipped when cleaning"), UiTheme.Font(7.8f, FontStyle.Regular), UiTheme.TextMuted,
                        R(292, y + 22, 222, 15), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

                    string removeHit = "ex.remove." + idx;
                    DrawSmallPillButton(g, new RectangleF(518, y + 8, 54, 26), Loc.T("移除", "Remove"), removeHit,
                        UiTheme.DangerSoft, UiTheme.DangerBorder, UiTheme.Danger);
                }
                g.Restore(state);
            }

            if (config.Exclusions.Count > ExVisibleRows)
                DrawExScrollbar(g);

            string hint = config.Exclusions.Count > ExVisibleRows
                ? Loc.T("共 " + config.Exclusions.Count + " 个  ·  滚轮滚动查看更多",
                        config.Exclusions.Count + " total · Scroll for more")
                : Loc.T("程序名不区分大小写，无需填写 .exe 后缀", "Case-insensitive; the .exe suffix is optional");
            UiTheme.Text(g, hint, UiTheme.Font(8f, FontStyle.Regular), UiTheme.TextMuted,
                R(248, 540, 332, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);

            // Right card: running processes.
            RectangleF right = R(620, 108, 312, 476);
            UiTheme.DrawCard(g, right, S(18), scale);
            UiTheme.Text(g, Loc.T("正在运行的程序", "Running programs"), UiTheme.Font(10.5f, FontStyle.Bold), UiTheme.Ink,
                R(644, 124, 196, 24), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            bool refreshHover = IsHover("sug.refresh");
            RectangleF refreshRect = R(848, 124, 60, 24);
            if (refreshHover || IsPressed("sug.refresh")) UiTheme.FillRound(g, refreshRect, S(12), UiTheme.AccentSoft);
            UiTheme.Text(g, Loc.T("刷新", "Refresh"), UiTheme.Font(8.4f, FontStyle.Bold), refreshHover ? UiTheme.AccentDark : UiTheme.Accent,
                refreshRect, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);

            // Two-view segmented tabs: flat task-manager style vs. folded-by-program style.
            RectangleF seg = R(644, 150, 264, 26);
            UiTheme.FillRound(g, seg, S(9), UiTheme.SegBg);
            string[] tabLabels = new string[] { Loc.T("任务管理器", "Task Manager"), Loc.T("折叠分组", "Grouped") };
            for (int i = 0; i < 2; i++)
            {
                bool selected = runMode == i;
                string tabId = "sug.mode." + i;
                bool tabHover = IsHover(tabId) && !selected;
                RectangleF cell = R(644 + i * 132, 150, 132, 26);
                RectangleF inner = new RectangleF(cell.X + S(2), cell.Y + S(2), cell.Width - S(4), cell.Height - S(4));
                if (selected) UiTheme.FillRound(g, inner, S(7), UiTheme.Accent);
                else if (tabHover) UiTheme.FillRound(g, inner, S(7), UiTheme.SegHover);
                Color tabColor = selected ? UiTheme.OnAccent : (tabHover ? UiTheme.Ink : UiTheme.TextSecondary);
                UiTheme.Text(g, tabLabels[i], UiTheme.Font(8.3f, selected ? FontStyle.Bold : FontStyle.Regular), tabColor,
                    cell, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            }
            string runHint = runMode == 0
                ? Loc.T("每个进程单独列出，滚轮查看全部", "One row per process · scroll to see all")
                : Loc.T("同一程序折叠分组，点击箭头展开", "Grouped by program · click an arrow to expand");
            UiTheme.Text(g, runHint, UiTheme.Font(7.6f, FontStyle.Regular), UiTheme.TextMuted,
                R(644, 178, 264, 16), UiTheme.Align.Left, UiTheme.VAlign.Middle, false);

            if (displayRows.Count == 0)
            {
                RectangleF badge = R(758, 286, 36, 36);
                using (SolidBrush b = new SolidBrush(UiTheme.AccentSoft))
                    g.FillEllipse(b, badge.X, badge.Y, badge.Width, badge.Height);
                Icons.Check(g, R(767, 295, 18, 18), UiTheme.AccentDark);
                UiTheme.Text(g, Loc.T("暂时没有可显示的程序", "No programs to show"), UiTheme.Font(9.2f, FontStyle.Bold), UiTheme.Ink,
                    R(648, 332, 256, 22), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
                UiTheme.Text(g, Loc.T("稍后点击「刷新」，或在上方手动输入", "Click Refresh later or type a name above"), UiTheme.Font(8.1f, FontStyle.Regular), UiTheme.TextMuted,
                    R(648, 354, 256, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, true);
            }
            else
            {
                GraphicsState sugState = g.Save();
                g.SetClip(new RectangleF(S(644), S(SugListTop), S(264), S(SugVisibleRows * SugRowHeight - 2)));
                for (int row = 0; row < SugVisibleRows; row++)
                {
                    int idx = sugScroll + row;
                    if (idx >= displayRows.Count) break;
                    RunningRow info = displayRows[idx];
                    float y = SugListTop + row * SugRowHeight;
                    string addHit = "sug.add." + idx;
                    string rowHit = "sug.row." + idx;
                    bool clickable = !info.IsProtected && !info.IsExcluded;
                    bool rowAddHover = clickable && IsHover(addHit);
                    bool rowToggleHover = info.IsGroup && IsHover(rowHit);
                    bool rowHover = rowAddHover || rowToggleHover;
                    RectangleF rowRect = R(644, y + 1, 264, 39);
                    if (rowHover) UiTheme.FillRound(g, rowRect, S(10), UiTheme.RowHover);
                    else if (info.IsGroup) UiTheme.FillRound(g, rowRect, S(10), UiTheme.RowAlt);

                    float iconX, textX, nameW, chipX, infoX, infoW;
                    if (info.IsGroup)
                    {
                        DrawChevron(g, 646f, y + 12f, info.Expanded);
                        iconX = 662f; textX = 692f; nameW = 148f; chipX = 692f; infoX = 728f; infoW = 114f;
                        UiTheme.Text(g, info.Name, UiTheme.Font(8.9f, FontStyle.Bold), UiTheme.Ink,
                            R(textX, y + 2, nameW, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
                        DrawCategoryChip(g, chipX, y + 21, info.Category);
                        UiTheme.Text(g, info.ProcessCount + Loc.T(" 个进程 · ", " procs · ") + FormatUtil.FormatBytes(info.WorkingSetBytes),
                            UiTheme.Font(7.3f, FontStyle.Regular), UiTheme.TextMuted,
                            R(infoX, y + 21, infoW, 15), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
                        DrawAppIcon(g, iconX, y + 5, 26, info.Name, info.ExecutablePath);
                    }
                    else
                    {
                        bool child = runMode == 1;
                        iconX = child ? 665f : 652f;
                        float iconD = child ? 22f : 26f;
                        textX = child ? 695f : 686f;
                        nameW = child ? 147f : 154f;
                        chipX = textX;
                        infoX = textX + 36f;
                        infoW = 846f - infoX;
                        UiTheme.Text(g, info.Name, UiTheme.Font(8.6f, FontStyle.Bold), UiTheme.Ink,
                            R(textX, y + 2, nameW, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
                        DrawCategoryChip(g, chipX, y + 21, info.Category);
                        UiTheme.Text(g, "PID " + info.Pid + " · " + FormatUtil.FormatBytes(info.WorkingSetBytes),
                            UiTheme.Font(7.3f, FontStyle.Regular), UiTheme.TextMuted,
                            R(infoX, y + 21, infoW, 15), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);
                        DrawAppIcon(g, iconX, y + (child ? 7f : 5f), iconD, info.Name, info.ExecutablePath);
                    }

                    RectangleF btn = R(846, y + 6, 56, 26);
                    string btnText;
                    Color bg, fg;
                    if (info.IsProtected)
                    {
                        btnText = Loc.T("受保护", "Protected");
                        bg = UiTheme.DisabledBg;
                        fg = UiTheme.TextMuted;
                    }
                    else if (info.IsExcluded)
                    {
                        btnText = Loc.T("已排除", "Excluded");
                        bg = UiTheme.AccentSoft;
                        fg = UiTheme.AccentDark;
                    }
                    else
                    {
                        btnText = Loc.T("+ 排除", "Exclude");
                        bool pressed = IsPressed(addHit);
                        bg = pressed ? UiTheme.AccentPressed : (rowAddHover ? UiTheme.Accent : UiTheme.AccentSoft);
                        fg = rowAddHover || pressed ? UiTheme.OnAccent : UiTheme.AccentDark;
                    }
                    UiTheme.FillRound(g, btn, S(13), bg);
                    UiTheme.Text(g, btnText, UiTheme.Font(8.1f, FontStyle.Bold), fg,
                        btn, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
                }
                g.Restore(sugState);
                if (displayRows.Count > SugVisibleRows) DrawSugScrollbar(g);
            }

            string footer = runMode == 0
                ? Loc.T("按内存占用排序", "Sorted by memory")
                : Loc.T("按程序总内存排序", "Sorted by group memory");
            if (displayRows.Count > 0)
            {
                if (displayRows.Count > SugVisibleRows)
                {
                    int firstVisible = sugScroll + 1;
                    int lastVisible = Math.Min(displayRows.Count, sugScroll + SugVisibleRows);
                    footer += " · " + firstVisible + "-" + lastVisible + " / " + displayRows.Count;
                }
                else
                {
                    footer += Loc.T(" · 共 " + displayRows.Count + " 个", " · " + displayRows.Count + " total");
                }
            }
            UiTheme.Text(g, footer, UiTheme.Font(8f, FontStyle.Regular), UiTheme.TextMuted,
                R(644, 546, 264, 18), UiTheme.Align.Left, UiTheme.VAlign.Middle, true);

            string protectHint = config.KillNonExcluded
                ? Loc.T("系统程序、安全软件、关键进程始终受保护；非排除的普通程序会被结束。",
                        "System programs, security software and critical processes stay protected; non-excluded normal programs will be closed.")
                : Loc.T("系统关键进程、前台程序与最近使用过的程序始终受保护，无需手动添加。",
                        "Critical system processes, foreground programs and recently used programs are always protected automatically.");
            UiTheme.Text(g, protectHint, UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextMuted,
                R(224, 598, 708, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawChevron(Graphics g, float x, float y, bool expanded)
        {
            using (Pen pen = new Pen(expanded ? UiTheme.AccentDark : UiTheme.TextSecondary, Math.Max(1.4f, S(1.5f))))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                if (expanded)
                {
                    PointF[] pts = new PointF[]
                    {
                        new PointF(S(x), S(y + 3f)), new PointF(S(x + 4.5f), S(y + 8f)), new PointF(S(x + 9f), S(y + 3f))
                    };
                    g.DrawLines(pen, pts);
                }
                else
                {
                    PointF[] pts = new PointF[]
                    {
                        new PointF(S(x + 1.5f), S(y - 1f)), new PointF(S(x + 6.5f), S(y + 4f)), new PointF(S(x + 1.5f), S(y + 9f))
                    };
                    g.DrawLines(pen, pts);
                }
            }
        }

        private void DrawCategoryChip(Graphics g, float x, float y, ProcessCategory category)
        {
            Color bg, fg;
            if (UiTheme.IsDark)
            {
                switch (category)
                {
                    case ProcessCategory.Security:
                        bg = Color.FromArgb(70, 210, 70, 78); fg = Color.FromArgb(255, 176, 180); break;
                    case ProcessCategory.System:
                        bg = Color.FromArgb(70, 112, 142, 172); fg = Color.FromArgb(198, 220, 238); break;
                    case ProcessCategory.Background:
                        bg = Color.FromArgb(70, 138, 108, 230); fg = Color.FromArgb(214, 198, 255); break;
                    default:
                        bg = Color.FromArgb(64, 40, 180, 142); fg = Color.FromArgb(158, 242, 216); break;
                }
            }
            else
            {
                switch (category)
                {
                    case ProcessCategory.Security:
                        bg = Color.FromArgb(253, 235, 236); fg = Color.FromArgb(190, 58, 68); break;
                    case ProcessCategory.System:
                        bg = Color.FromArgb(231, 238, 245); fg = Color.FromArgb(77, 105, 131); break;
                    case ProcessCategory.Background:
                        bg = Color.FromArgb(240, 237, 252); fg = Color.FromArgb(106, 84, 192); break;
                    default:
                        bg = Color.FromArgb(224, 245, 238); fg = Color.FromArgb(12, 122, 98); break;
                }
            }
            RectangleF rect = R(x, y, 32, 15);
            UiTheme.FillRound(g, rect, S(7.5f), bg);
            UiTheme.Text(g, ProcessPolicy.CategoryLabel(category), UiTheme.Font(7.2f, FontStyle.Bold), fg,
                rect, UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawExclusionEmptyState(Graphics g)
        {
            float cx = 414f;
            using (SolidBrush b = new SolidBrush(UiTheme.AccentSoft))
                g.FillEllipse(b, S(cx - 27), S(284), S(54), S(54));
            Icons.ListIcon(g, R(cx - 12, 299, 24, 24), UiTheme.AccentDark);
            UiTheme.Text(g, Loc.T("还没有手动排除的程序", "No manual exclusions yet"), UiTheme.Font(10f, FontStyle.Bold), UiTheme.Ink,
                R(252, 352, 324, 22), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
            UiTheme.Text(g, Loc.T("在上方输入程序名，或从右侧列表点击「+ 排除」", "Type a name above or click Exclude on the right"), UiTheme.Font(8.2f, FontStyle.Regular), UiTheme.TextSecondary,
                R(252, 377, 324, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, true);
            UiTheme.Text(g, Loc.T("系统程序、安全软件与关键进程已自动受保护。", "System, security and critical processes stay protected."), UiTheme.Font(8f, FontStyle.Regular), UiTheme.TextMuted,
                R(252, 397, 324, 18), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawExScrollbar(Graphics g)
        {
            float trackX = 588f, trackY = ExListTop, trackW = 4f, trackH = ExVisibleRows * ExRowHeight - 2f;
            UiTheme.FillRound(g, R(trackX, trackY, trackW, trackH), S(2), UiTheme.Track);
            int count = config.Exclusions.Count;
            if (count <= ExVisibleRows) return;
            float thumbH = Math.Max(30f, trackH * ExVisibleRows / (float)count);
            int max = count - ExVisibleRows;
            float t = max > 0 ? exScroll / (float)max : 0f;
            float thumbY = trackY + (trackH - thumbH) * t;
            UiTheme.FillRound(g, R(trackX, thumbY, trackW, thumbH), S(2), UiTheme.ScrollThumb);
        }

        private static int BadgeIndex(string name)
        {
            int h = 17;
            if (!string.IsNullOrEmpty(name))
            {
                string lower = name.ToLowerInvariant();
                for (int i = 0; i < lower.Length; i++) h = (h * 31 + lower[i]) & 0x7FFFFFFF;
            }
            return h % BadgeBg.Length;
        }

        private void DrawAppBadge(Graphics g, float x, float y, float d, string name, float fontSize)
        {
            int idx = BadgeIndex(name);
            using (SolidBrush b = new SolidBrush(BadgeBg[idx]))
                g.FillEllipse(b, S(x), S(y), S(d), S(d));
            string letter = "?";
            if (!string.IsNullOrEmpty(name)) letter = char.ToUpperInvariant(name[0]).ToString();
            UiTheme.Text(g, letter, UiTheme.Number(fontSize, FontStyle.Bold), BadgeFg[idx],
                R(x, y, d, d), UiTheme.Align.Center, UiTheme.VAlign.Middle, false);
        }

        private void DrawSugScrollbar(Graphics g)
        {
            float trackX = 918f, trackY = SugListTop, trackW = 4f, trackH = SugVisibleRows * SugRowHeight - 2f;
            UiTheme.FillRound(g, R(trackX, trackY, trackW, trackH), S(2), UiTheme.Track);
            int count = displayRows.Count;
            if (count <= SugVisibleRows) return;
            float thumbH = Math.Max(30f, trackH * SugVisibleRows / (float)count);
            int max = count - SugVisibleRows;
            float t = max > 0 ? sugScroll / (float)max : 0f;
            float thumbY = trackY + (trackH - thumbH) * t;
            UiTheme.FillRound(g, R(trackX, thumbY, trackW, thumbH), S(2), UiTheme.ScrollThumb);
        }

        private void RememberIconPath(string name, string path)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(path)) return;
            appIconPaths[name] = path;
            appIconsMissing.Remove(name);
        }

        private Icon GetAppIcon(string name, string pathHint)
        {
            if (string.IsNullOrEmpty(name)) return null;
            Icon cached;
            if (appIcons.TryGetValue(name, out cached)) return cached;
            if (appIconsMissing.Contains(name)) return null;

            string path = pathHint;
            if (string.IsNullOrEmpty(path))
            {
                string stored;
                if (appIconPaths.TryGetValue(name, out stored)) path = stored;
            }
            if (string.IsNullOrEmpty(path))
            {
                try
                {
                    Process[] ps = Process.GetProcessesByName(name);
                    for (int i = 0; i < ps.Length; i++)
                    {
                        try
                        {
                            string file = ps[i].MainModule.FileName;
                            if (!string.IsNullOrEmpty(file)) { path = file; break; }
                        }
                        catch { }
                        finally { try { ps[i].Dispose(); } catch { } }
                    }
                }
                catch { }
            }
            if (string.IsNullOrEmpty(path))
            {
                appIconsMissing.Add(name);
                return null;
            }
            appIconPaths[name] = path;

            int px = Math.Max(16, (int)Math.Round(26f * scale));
            IntPtr handle = Native.ExtractIconHandle(path, px);
            Icon icon = null;
            if (handle != IntPtr.Zero)
            {
                try
                {
                    using (Icon temp = Icon.FromHandle(handle))
                    {
                        icon = (Icon)temp.Clone();
                    }
                }
                catch { icon = null; }
                finally
                {
                    try { Native.DestroyIcon(handle); } catch { }
                }
            }
            if (icon == null)
            {
                try { if (File.Exists(path)) icon = Icon.ExtractAssociatedIcon(path); }
                catch { icon = null; }
            }
            if (icon != null)
            {
                appIcons[name] = icon;
                return icon;
            }
            appIconsMissing.Add(name);
            return null;
        }

        private void DrawAppIcon(Graphics g, float x, float y, float d, string name, string pathHint)
        {
            Icon icon = GetAppIcon(name, pathHint);
            if (icon != null)
            {
                try
                {
                    g.DrawIcon(icon, new Rectangle(
                        (int)Math.Round(S(x)), (int)Math.Round(S(y)),
                        (int)Math.Round(S(d)), (int)Math.Round(S(d))));
                    return;
                }
                catch { }
            }
            DrawAppBadge(g, x, y, d, name, d * 0.34f);
        }

        private void RefreshSuggestions()
        {
            appIconsMissing.Clear();
            runningProcesses = Cleaner.GetRunningProcesses(0);
            for (int i = 0; i < runningProcesses.Count; i++)
            {
                RunningProcessInfo p = runningProcesses[i];
                if (!string.IsNullOrEmpty(p.ExecutablePath)) RememberIconPath(p.Name, p.ExecutablePath);
            }
            RebuildDisplayRows();
            if (sugScroll < 0) sugScroll = 0;
            int max = Math.Max(0, displayRows.Count - SugVisibleRows);
            if (sugScroll > max) sugScroll = max;
        }

        private RunningRow BuildRunningRow(RunningProcessInfo p)
        {
            RunningRow row = new RunningRow();
            row.IsGroup = false;
            row.Name = p.Name;
            row.GroupKey = "";
            row.Pid = p.Pid;
            row.WorkingSetBytes = p.WorkingSetBytes;
            row.ProcessCount = 1;
            row.Category = p.Category;
            row.HasVisibleWindow = p.HasVisibleWindow;
            row.ExecutablePath = p.ExecutablePath ?? "";
            row.IsProtected = ProcessPolicy.IsAlwaysProtected(p.Name);
            row.IsExcluded = config.HasExclusion(ProcessPolicy.NormalizeExclusion(p.Name));
            return row;
        }

        private void RebuildDisplayRows()
        {
            List<RunningRow> rows = new List<RunningRow>();
            if (runMode == 0)
            {
                for (int i = 0; i < runningProcesses.Count; i++)
                    rows.Add(BuildRunningRow(runningProcesses[i]));
            }
            else
            {
                Dictionary<string, List<RunningProcessInfo>> groups =
                    new Dictionary<string, List<RunningProcessInfo>>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, string> displayNames =
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < runningProcesses.Count; i++)
                {
                    RunningProcessInfo p = runningProcesses[i];
                    string key = ProcessPolicy.NormalizeExclusion(p.Name);
                    if (key.Length == 0) key = p.Name.ToLowerInvariant();
                    List<RunningProcessInfo> members;
                    if (!groups.TryGetValue(key, out members))
                    {
                        members = new List<RunningProcessInfo>();
                        groups[key] = members;
                        displayNames[key] = p.Name;
                    }
                    members.Add(p);
                }

                List<KeyValuePair<string, List<RunningProcessInfo>>> ordered =
                    new List<KeyValuePair<string, List<RunningProcessInfo>>>(groups);
                ordered.Sort(delegate(KeyValuePair<string, List<RunningProcessInfo>> a,
                                      KeyValuePair<string, List<RunningProcessInfo>> b)
                {
                    long ma = 0, mb = 0;
                    for (int i = 0; i < a.Value.Count; i++) ma += a.Value[i].WorkingSetBytes;
                    for (int i = 0; i < b.Value.Count; i++) mb += b.Value[i].WorkingSetBytes;
                    int c = mb.CompareTo(ma);
                    if (c != 0) return c;
                    return string.Compare(displayNames[a.Key], displayNames[b.Key], StringComparison.OrdinalIgnoreCase);
                });

                HashSet<string> alive = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < ordered.Count; i++)
                {
                    string key = ordered[i].Key;
                    alive.Add(key);
                    List<RunningProcessInfo> members = ordered[i].Value;
                    members.Sort(delegate(RunningProcessInfo a, RunningProcessInfo b)
                    {
                        int c = b.WorkingSetBytes.CompareTo(a.WorkingSetBytes);
                        if (c != 0) return c;
                        return a.Pid.CompareTo(b.Pid);
                    });
                    RunningProcessInfo top = members[0];
                    RunningRow group = new RunningRow();
                    group.IsGroup = true;
                    group.Name = displayNames[key];
                    group.GroupKey = key;
                    group.Pid = 0;
                    group.ProcessCount = members.Count;
                    group.Category = top.Category;
                    for (int m = 0; m < members.Count; m++)
                    {
                        if (members[m].Category == ProcessCategory.Application)
                        {
                            group.Category = ProcessCategory.Application;
                            break;
                        }
                    }
                    group.ExecutablePath = top.ExecutablePath ?? "";
                    group.IsProtected = ProcessPolicy.IsAlwaysProtected(top.Name);
                    group.IsExcluded = config.HasExclusion(key);
                    group.Expanded = expandedGroups.Contains(key);
                    for (int m = 0; m < members.Count; m++)
                        group.WorkingSetBytes += members[m].WorkingSetBytes;
                    rows.Add(group);
                    if (group.Expanded)
                    {
                        for (int m = 0; m < members.Count; m++)
                            rows.Add(BuildRunningRow(members[m]));
                    }
                }
                List<string> stale = new List<string>();
                foreach (string key in expandedGroups)
                    if (!alive.Contains(key)) stale.Add(key);
                for (int i = 0; i < stale.Count; i++) expandedGroups.Remove(stale[i]);
            }
            displayRows = rows;
            int max = Math.Max(0, displayRows.Count - SugVisibleRows);
            if (sugScroll > max) sugScroll = max;
            if (sugScroll < 0) sugScroll = 0;
        }

        private void ExInputKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                AddExclusionFromInput();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                exInput.Text = "";
                ActiveControl = null;
                Invalidate();
                e.SuppressKeyPress = true;
            }
        }

        private void AddExclusionFromInput()
        {
            string raw = exInput != null ? exInput.Text : "";
            string normalized = ProcessPolicy.NormalizeExclusion(raw);
            if (normalized.Length == 0)
            {
                if (raw != null && raw.Trim().Length > 0) ShowToast(Loc.T("程序名格式不正确，例如 chrome 或 chrome.exe", "Invalid program name. Try chrome or chrome.exe"), true);
                else ShowToast(Loc.T("请输入程序名，例如 chrome", "Enter a program name, for example chrome"), true);
                return;
            }
            if (ProcessPolicy.IsAlwaysProtected(normalized))
            {
                ShowToast(Loc.T("该程序属于系统关键进程，已自动保护，无需加入排除名单", "This is a critical system program and is already protected; no need to exclude it"), false);
                exInput.Text = "";
                Invalidate();
                return;
            }
            if (config.HasExclusion(normalized))
            {
                ShowToast(Loc.T("该程序已在排除名单中", "This program is already on the exclusion list"), true);
                return;
            }
            config.AddExclusion(normalized);
            exInput.Text = "";
            SaveConfigQuietly();
            int max = Math.Max(0, config.Exclusions.Count - ExVisibleRows);
            exScroll = max;
            RefreshSuggestions();
            ShowToast(Loc.T("已加入排除名单：", "Added to exclusions: ") + normalized, false);
            Invalidate();
            exInput.Focus();
        }

        private void AddExclusionFromSuggestion(int idx)
        {
            if (idx < 0 || idx >= displayRows.Count) return;
            RunningRow row = displayRows[idx];
            if (row.IsProtected)
            {
                ShowToast(Loc.T("该程序属于系统关键进程，已自动保护", "This is a critical system program and is already protected"), false);
                return;
            }
            if (row.IsExcluded)
            {
                ShowToast(Loc.T("该程序已在排除名单中", "This program is already on the exclusion list"), false);
                return;
            }
            string name = row.IsGroup ? row.GroupKey : row.Name;
            string normalized = ProcessPolicy.NormalizeExclusion(name);
            if (normalized.Length == 0) return;
            if (ProcessPolicy.IsAlwaysProtected(normalized))
            {
                ShowToast(Loc.T("该程序属于系统关键进程，已自动保护", "This is a critical system program and is already protected"), false);
                return;
            }
            if (config.HasExclusion(normalized))
            {
                ShowToast(Loc.T("该程序已在排除名单中", "This program is already on the exclusion list"), true);
                RefreshSuggestions();
                Invalidate();
                return;
            }
            config.AddExclusion(normalized);
            SaveConfigQuietly();
            int max = Math.Max(0, config.Exclusions.Count - ExVisibleRows);
            exScroll = max;
            RefreshSuggestions();
            ShowToast(Loc.T("已排除：", "Excluded: ") + normalized + Loc.T("，清理时会自动跳过", "; it will be skipped during cleaning") , false);
            Invalidate();
        }
    }
}
