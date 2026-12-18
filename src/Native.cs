using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace QingFengMem
{
    internal static class Native
    {
        public const int WmAppOpen = 0x8001;
        public const int WmAppClean = 0x8002;

        public const uint ProcessQueryInformation = 0x0400;
        public const uint ProcessSetQuota = 0x0100;
        public const uint ProcessQueryLimitedInformation = 0x1000;
        public const uint ProcessTerminate = 0x0001;

        public const int SwShow = 5;
        public const int SwRestore = 9;
        public const int GwlExStyle = -20;
        public const int GwlStyle = -16;
        public const int WsExToolWindow = 0x00000080;
        public const uint GwOwner = 4;
        public const int DwmwaCloaked = 14;
        public const int WmNcLButtonDown = 0x00A1;
        public const int WmNcHitTest = 0x0084;
        public const int HtCaption = 2;
        public const int HtLeft = 10;
        public const int HtRight = 11;
        public const int HtTop = 12;
        public const int HtTopLeft = 13;
        public const int HtTopRight = 14;
        public const int HtBottom = 15;
        public const int HtBottomLeft = 16;
        public const int HtBottomRight = 17;

        /// <summary>v2.3: hit-test the borderless window edges for native resize handles.
        /// Returns 0 when the point is inside the client area (not a resize edge).</summary>
        public static int ResizeHitTest(IntPtr hWnd, int screenX, int screenY, int edge)
        {
            try
            {
                NativeRect rc;
                if (!GetWindowRect(hWnd, out rc)) return 0;
                bool left = screenX < rc.Left + edge;
                bool right = screenX > rc.Right - edge;
                bool top = screenY < rc.Top + edge;
                bool bottom = screenY > rc.Bottom - edge;
                if (left && top) return HtTopLeft;
                if (right && top) return HtTopRight;
                if (left && bottom) return HtBottomLeft;
                if (right && bottom) return HtBottomRight;
                if (left) return HtLeft;
                if (right) return HtRight;
                if (top) return HtTop;
                if (bottom) return HtBottom;
            }
            catch { }
            return 0;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeRect
        {
            public int Left, Top, Right, Bottom;
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out NativeRect rect);

        public const int SystemMemoryListInformation = 80;
        public const int MemoryPurgeStandbyList = 4;
        public const int SePrivilegeEnabled = 0x00000002;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MemoryStatusEx
        {
            public uint Length;
            public uint MemoryLoad;
            public ulong TotalPhys;
            public ulong AvailPhys;
            public ulong TotalPageFile;
            public ulong AvailPageFile;
            public ulong TotalVirtual;
            public ulong AvailVirtual;
            public ulong AvailExtendedVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Luid
        {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct TokenPrivileges
        {
            public int PrivilegeCount;
            public Luid Luid;
            public int Attributes;
        }

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsProcessCritical(IntPtr hProcess, [MarshalAs(UnmanagedType.Bool)] out bool critical);

        [DllImport("psapi.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EmptyWorkingSet(IntPtr hProcess);

        [DllImport("ntdll.dll")]
        public static extern int NtSetSystemInformation(int systemInformationClass, ref int systemInformation, int systemInformationLength);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool OpenProcessToken(IntPtr processHandle, uint desiredAccess, out IntPtr tokenHandle);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool LookupPrivilegeValue(string systemName, string name, out Luid luid);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool AdjustTokenPrivileges(IntPtr tokenHandle, [MarshalAs(UnmanagedType.Bool)] bool disableAllPrivileges, ref TokenPrivileges newState, int bufferLength, IntPtr previousState, IntPtr returnLength);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsIconic(IntPtr hWnd);

        public const int WsThickFrame = 0x00040000;

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
        private static extern int GetWindowLong32(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
        private static extern int SetWindowLong32(IntPtr hWnd, int nIndex, int dwNewLong);

        private static long GetWindowStyleLong(IntPtr hWnd, int nIndex)
        {
            if (IntPtr.Size == 8) return GetWindowLongPtr(hWnd, nIndex).ToInt64();
            return GetWindowLong32(hWnd, nIndex);
        }

        private static void SetWindowStyleLong(IntPtr hWnd, int nIndex, long value)
        {
            if (IntPtr.Size == 8) SetWindowLongPtr(hWnd, nIndex, new IntPtr(value));
            else SetWindowLong32(hWnd, nIndex, (int)value);
        }

        /// <summary>v2.3: add WS_THICKFRAME to a borderless form so Windows provides
        /// native edge resizing, while our custom paint and rounded region stay intact.</summary>
        public static void EnableResize(IntPtr hWnd)
        {
            try
            {
                long style = GetWindowStyleLong(hWnd, GwlStyle);
                if ((style & WsThickFrame) == 0)
                    SetWindowStyleLong(hWnd, GwlStyle, style | WsThickFrame);
            }
            catch { }
        }

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out int value, int size);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        public const int DwmwaUseImmersiveDarkMode = 20;

        public static void TrySetDarkTitleBar(IntPtr hwnd, bool dark)
        {
            try
            {
                if (hwnd == IntPtr.Zero) return;
                int v = dark ? 1 : 0;
                DwmSetWindowAttribute(hwnd, DwmwaUseImmersiveDarkMode, ref v, sizeof(int));
            }
            catch { }
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string className, string windowName);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
        public static extern IntPtr SendMessageCue(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static bool TryGetPhysicalMemory(out ulong totalBytes, out ulong availableBytes)
        {
            totalBytes = 0;
            availableBytes = 0;
            try
            {
                MemoryStatusEx m = new MemoryStatusEx();
                m.Length = (uint)Marshal.SizeOf(typeof(MemoryStatusEx));
                if (!GlobalMemoryStatusEx(ref m)) return false;
                totalBytes = m.TotalPhys;
                availableBytes = m.AvailPhys;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static string TryGetForegroundProcessName()
        {
            try
            {
                IntPtr h = GetForegroundWindow();
                if (h == IntPtr.Zero) return "";
                uint pid;
                GetWindowThreadProcessId(h, out pid);
                if (pid == 0) return "";
                using (System.Diagnostics.Process p = System.Diagnostics.Process.GetProcessById((int)pid))
                {
                    return p.ProcessName;
                }
            }
            catch
            {
                return "";
            }
        }

        /// <summary>Returns PIDs that currently own a visible, non-minimized, uncloaked top-level window.</summary>
        public static HashSet<int> GetVisibleWindowPids()
        {
            HashSet<int> result = new HashSet<int>();
            try
            {
                EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
                {
                    try
                    {
                        if (!IsWindowVisible(hWnd) || IsIconic(hWnd)) return true;
                        if (GetWindow(hWnd, GwOwner) != IntPtr.Zero) return true;
                        if ((GetWindowStyleLong(hWnd, GwlExStyle) & WsExToolWindow) != 0) return true;
                        int cloaked;
                        if (DwmGetWindowAttribute(hWnd, DwmwaCloaked, out cloaked, sizeof(int)) == 0 && cloaked != 0)
                            return true;
                        if (GetWindowTextLength(hWnd) == 0) return true;
                        uint pid;
                        GetWindowThreadProcessId(hWnd, out pid);
                        if (pid != 0) result.Add((int)pid);
                    }
                    catch { }
                    return true;
                }, IntPtr.Zero);
            }
            catch { }
            return result;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "PrivateExtractIconsW")]
        private static extern uint PrivateExtractIcons(string lpszFile, int nIconIndex, int cxIcon, int cyIcon,
            IntPtr[] phicon, uint[] piconid, uint nIcons, uint flags);

        /// <summary>Extracts the main icon of a file at the requested pixel size. Caller owns the returned HICON.</summary>
        public static IntPtr ExtractIconHandle(string path, int size)
        {
            if (string.IsNullOrEmpty(path)) return IntPtr.Zero;
            try
            {
                IntPtr[] icons = new IntPtr[1];
                uint[] ids = new uint[1];
                uint count = PrivateExtractIcons(path, 0, size, size, icons, ids, 1, 0);
                if (count == 0 || icons[0] == IntPtr.Zero) return IntPtr.Zero;
                return icons[0];
            }
            catch
            {
                return IntPtr.Zero;
            }
        }

        public static bool TryDisablePrivilege(string privilegeName)
        {
            IntPtr token = IntPtr.Zero;
            try
            {
                if (!OpenProcessToken(System.Diagnostics.Process.GetCurrentProcess().Handle, 0x0020 | 0x0008, out token))
                    return false;
                Luid luid;
                if (!LookupPrivilegeValue(null, privilegeName, out luid)) return false;
                TokenPrivileges tp = new TokenPrivileges();
                tp.PrivilegeCount = 1;
                tp.Luid = luid;
                tp.Attributes = 0;
                if (!AdjustTokenPrivileges(token, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero)) return false;
                return Marshal.GetLastWin32Error() == 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (token != IntPtr.Zero) CloseHandle(token);
            }
        }

        public static bool TryEnablePrivilege(string privilegeName)
        {
            IntPtr token = IntPtr.Zero;
            try
            {
                if (!OpenProcessToken(System.Diagnostics.Process.GetCurrentProcess().Handle, 0x0020 | 0x0008, out token))
                    return false;
                Luid luid;
                if (!LookupPrivilegeValue(null, privilegeName, out luid)) return false;
                TokenPrivileges tp = new TokenPrivileges();
                tp.PrivilegeCount = 1;
                tp.Luid = luid;
                tp.Attributes = SePrivilegeEnabled;
                if (!AdjustTokenPrivileges(token, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero)) return false;
                return Marshal.GetLastWin32Error() == 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (token != IntPtr.Zero) CloseHandle(token);
            }
        }
    }
}
