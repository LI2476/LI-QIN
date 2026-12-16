using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Principal;
using System.Threading;

namespace QingFengMem
{
    internal enum TrimOutcome
    {
        Trimmed = 0,
        Critical,
        OpenFailed,
        TrimFailed
    }

    internal enum TerminateOutcome
    {
        Terminated = 0,
        Critical,
        OpenFailed,
        TerminateFailed
    }

    internal sealed class CleanOptions
    {
        public HashSet<string> Exclusions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public bool DeepClean;
        public bool KillNonExcluded;
        public bool IsAdministrator;
        public string ForegroundName = "";
        public Dictionary<string, DateTime> RecentActive = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
    }

    internal sealed class CleanResult
    {
        public DateTime TimestampUtc = DateTime.UtcNow;
        public bool Manual;
        public bool DeepCleanRequested;
        public bool DeepCleanSucceeded;
        public string DeepCleanMessage = "";
        public long FreedBytes;
        public long BeforeAvailableBytes;
        public long AfterAvailableBytes;
        public int Processed;
        public bool KillRequested;
        public int Terminated;
        public int TerminateFailed;
        public int ActiveSkipped;
        public int ProtectedSkipped;
        public int ExcludedSkipped;
        public int Failed;
        public int SmallSkipped;
        public double DurationMs;

        public int TotalSkipped
        {
            get { return ActiveSkipped + ProtectedSkipped + ExcludedSkipped + Failed; }
        }
    }

    internal static class Cleaner
    {
        public static bool IsAdministrator()
        {
            try
            {
                using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
                {
                    WindowsPrincipal principal = new WindowsPrincipal(identity);
                    return principal.IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Enables the standby-purging privilege and asks the memory manager to drop
        /// cached standby pages. Returns true only when Windows reports success.
        /// </summary>
        public static bool TryPurgeStandbyList(out int status)
        {
            status = -1;
            try
            {
                Native.TryEnablePrivilege("SeProfileSingleProcessPrivilege");
                int command = Native.MemoryPurgeStandbyList;
                status = Native.NtSetSystemInformation(
                    Native.SystemMemoryListInformation, ref command, sizeof(int));
                return status == 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// One-call check for everything deep cleaning needs: administrator rights,
        /// the profiling privilege and a verified standby-list purge.
        /// </summary>
        public static bool TryPrepareDeepPrerequisites(out int status)
        {
            status = -1;
            if (!IsAdministrator())
            {
                status = -3;
                return false;
            }
            if (!Native.TryEnablePrivilege("SeProfileSingleProcessPrivilege"))
            {
                status = -2;
                return false;
            }
            int purgeStatus;
            if (TryPurgeStandbyList(out purgeStatus))
            {
                status = 0;
                return true;
            }
            status = purgeStatus;
            return false;
        }

        public static void RevokeDeepPrivilege()
        {
            try { Native.TryDisablePrivilege("SeProfileSingleProcessPrivilege"); }
            catch { }
        }

        public static string DescribeDeepFailure(int status)
        {
            if (status == 0) return "";
            if (status == -1) return Loc.T("备用内存清理调用失败", "Standby cleanup call failed");
            if (status == -2) return Loc.T("未能启用深度清理所需的系统特权", "The system privilege required for deep cleaning could not be enabled");
            if (status == -3) return Loc.T("需要管理员权限才能使用深度清理", "Administrator privileges are required for deep cleaning");
            uint code = unchecked((uint)status);
            if (code == 0xC0000061u || code == 0xC0000022u)
                return Loc.T("当前环境未授予所需权限", "The current environment did not grant the required permission");
            return Loc.T("备用内存清理失败（错误码 0x", "Standby cleanup failed (error code 0x") + code.ToString("X8") + Loc.T("）", ")");
        }

        internal static TrimOutcome TrimPid(int pid)
        {
            IntPtr handle = Native.OpenProcess(
                Native.ProcessQueryInformation | Native.ProcessQueryLimitedInformation | Native.ProcessSetQuota, false, pid);
            if (handle == IntPtr.Zero) return TrimOutcome.OpenFailed;
            try
            {
                try
                {
                    bool critical;
                    if (Native.IsProcessCritical(handle, out critical) && critical)
                        return TrimOutcome.Critical;
                }
                catch (EntryPointNotFoundException) { }
                catch (DllNotFoundException) { }

                return Native.EmptyWorkingSet(handle) ? TrimOutcome.Trimmed : TrimOutcome.TrimFailed;
            }
            finally
            {
                Native.CloseHandle(handle);
            }
        }

        internal static TerminateOutcome TerminatePid(int pid)
        {
            IntPtr handle = Native.OpenProcess(Native.ProcessTerminate | Native.ProcessQueryLimitedInformation, false, pid);
            if (handle == IntPtr.Zero) return TerminateOutcome.OpenFailed;
            try
            {
                try
                {
                    bool critical;
                    if (Native.IsProcessCritical(handle, out critical) && critical)
                        return TerminateOutcome.Critical;
                }
                catch (EntryPointNotFoundException) { }
                catch (DllNotFoundException) { }

                return Native.TerminateProcess(handle, 1) ? TerminateOutcome.Terminated : TerminateOutcome.TerminateFailed;
            }
            finally
            {
                Native.CloseHandle(handle);
            }
        }

        /// <summary>
        /// Standard mode releases the working sets of idle background processes without terminating anything.
        /// When options.KillNonExcluded is enabled, processes belonging to the current user are terminated
        /// after a strict safety gate: Windows binaries, security software, protected names, critical
        /// processes, excluded names, other sessions and this tool itself are never kill targets.
        /// </summary>
        public static CleanResult Clean(CleanOptions options)
        {
            if (options == null) options = new CleanOptions();
            Stopwatch sw = Stopwatch.StartNew();
            CleanResult result = new CleanResult();
            result.DeepCleanRequested = options.DeepClean;
            result.KillRequested = options.KillNonExcluded;

            ulong totalBefore, availBefore;
            if (!Native.TryGetPhysicalMemory(out totalBefore, out availBefore))
            {
                result.Failed = 1;
                result.DeepCleanMessage = Loc.T("读取系统内存状态失败", "Could not read system memory status");
                sw.Stop();
                result.DurationMs = sw.Elapsed.TotalMilliseconds;
                return result;
            }
            result.BeforeAvailableBytes = (long)availBefore;

            int selfPid = Process.GetCurrentProcess().Id;
            int currentSession = Process.GetCurrentProcess().SessionId;
            HashSet<int> visiblePids = Native.GetVisibleWindowPids();
            string foreground = Native.TryGetForegroundProcessName();
            if (foreground.Length == 0) foreground = options.ForegroundName ?? "";
            DateTime now = DateTime.Now;
            HashSet<string> exclusions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (options.Exclusions != null)
            {
                foreach (string raw in options.Exclusions)
                {
                    string normalized = ProcessPolicy.NormalizeExclusion(raw);
                    if (normalized.Length > 0) exclusions.Add(normalized);
                }
            }

            Process[] processes;
            try
            {
                processes = Process.GetProcesses();
            }
            catch
            {
                result.Failed = 1;
                result.DeepCleanMessage = Loc.T("枚举进程失败", "Could not enumerate processes");
                sw.Stop();
                result.DurationMs = sw.Elapsed.TotalMilliseconds;
                return result;
            }

            for (int i = 0; i < processes.Length; i++)
            {
                Process process = processes[i];
                int pid = 0;
                try
                {
                    pid = process.Id;
                    ProcessFacts facts = new ProcessFacts();
                    facts.Pid = pid;
                    try { facts.Name = process.ProcessName; }
                    catch { result.Failed++; continue; }

                    if (facts.Name.Length == 0) continue;

                    // Fast classification first so we do not even open protected processes.
                    int session;
                    try { session = process.SessionId; }
                    catch { result.Failed++; continue; }
                    facts.SessionId = session;

                    ProcessFacts probe = new ProcessFacts
                    {
                        Pid = pid,
                        Name = facts.Name,
                        SessionId = session,
                        WorkingSetBytes = long.MaxValue,
                        HasVisibleWindow = false,
                        IsCritical = false
                    };
                    SkipReason quick = options.KillNonExcluded
                        ? ProcessPolicy.ClassifyForKill(probe, exclusions, currentSession, selfPid)
                        : ProcessPolicy.Classify(probe, exclusions, foreground, options.RecentActive, currentSession, selfPid, now);

                    if (quick != SkipReason.None)
                    {
                        CountSkip(result, quick);
                        continue;
                    }

                    try { facts.WorkingSetBytes = process.WorkingSet64; }
                    catch { facts.WorkingSetBytes = 0; }
                    facts.HasVisibleWindow = visiblePids.Contains(pid);
                    facts.IsCritical = false;

                    if (options.KillNonExcluded)
                    {
                        string exePath = "";
                        try { exePath = process.MainModule.FileName ?? ""; }
                        catch { exePath = ""; }

                        if (!ProcessPolicy.IsSafeKillTarget(facts, exePath, exclusions, currentSession, selfPid))
                        {
                            result.ProtectedSkipped++;
                            continue;
                        }

                        TerminateOutcome termination = TerminatePid(pid);
                        if (termination == TerminateOutcome.Terminated) result.Terminated++;
                        else if (termination == TerminateOutcome.Critical) result.ProtectedSkipped++;
                        else result.TerminateFailed++;
                        continue;
                    }

                    SkipReason reason = ProcessPolicy.Classify(
                        facts, exclusions, foreground, options.RecentActive, currentSession, selfPid, now);
                    if (reason != SkipReason.None)
                    {
                        CountSkip(result, reason);
                        continue;
                    }

                    // Re-check the foreground app right before trimming; the user may have
                    // switched to it while this pass was running.
                    string liveForeground = Native.TryGetForegroundProcessName();
                    if (liveForeground.Length > 0 && string.Equals(
                        ProcessPolicy.NormalizeExclusion(liveForeground),
                        ProcessPolicy.NormalizeExclusion(facts.Name), StringComparison.OrdinalIgnoreCase))
                    {
                        result.ActiveSkipped++;
                        continue;
                    }

                    TrimOutcome outcome = TrimPid(pid);
                    if (outcome == TrimOutcome.Trimmed) result.Processed++;
                    else if (outcome == TrimOutcome.Critical) result.ProtectedSkipped++;
                    else result.Failed++;
                }
                catch
                {
                    result.Failed++;
                }
                finally
                {
                    try { process.Dispose(); }
                    catch { }
                }
            }

            if (options.DeepClean)
            {
                if (!options.IsAdministrator)
                {
                    result.DeepCleanSucceeded = false;
                    result.DeepCleanMessage = Loc.T("深度清理需要管理员权限", "Deep cleaning requires administrator privileges");
                }
                else
                {
                    int status;
                    if (TryPurgeStandbyList(out status))
                    {
                        result.DeepCleanSucceeded = true;
                    }
                    else
                    {
                        result.DeepCleanSucceeded = false;
                        result.DeepCleanMessage = Loc.T("深度清理未生效：", "Deep clean did not take effect: ") + DescribeDeepFailure(status) + Loc.T("，已完成标准清理", ". Standard cleanup was completed instead");
                    }
                }
            }

            // Give the memory manager a brief moment to update the available count.
            Thread.Sleep(120);
            ulong totalAfter, availAfter;
            if (Native.TryGetPhysicalMemory(out totalAfter, out availAfter))
            {
                result.AfterAvailableBytes = (long)availAfter;
                long delta = (long)availAfter - (long)availBefore;
                result.FreedBytes = delta > 0 ? delta : 0;
            }
            else
            {
                result.AfterAvailableBytes = result.BeforeAvailableBytes;
            }

            sw.Stop();
            result.DurationMs = sw.Elapsed.TotalMilliseconds;
            return result;
        }

        private static void CountSkip(CleanResult result, SkipReason reason)
        {
            if (ProcessPolicy.IsActiveReason(reason)) result.ActiveSkipped++;
            else if (ProcessPolicy.IsProtectionReason(reason)) result.ProtectedSkipped++;
            else if (reason == SkipReason.UserExcluded) result.ExcludedSkipped++;
            else if (reason == SkipReason.Small) result.SmallSkipped++;
            else if (reason == SkipReason.Inaccessible) result.Failed++;
        }

        /// <summary>Lightweight aggregate of running applications, used by the exclusion page.</summary>
        public static List<AppMemoryInfo> GetRunningApps(int maxCount)
        {
            Dictionary<string, AppMemoryInfo> byName = new Dictionary<string, AppMemoryInfo>(StringComparer.OrdinalIgnoreCase);
            int selfPid = Process.GetCurrentProcess().Id;
            int session = Process.GetCurrentProcess().SessionId;
            Process[] processes;
            try { processes = Process.GetProcesses(); }
            catch { return new List<AppMemoryInfo>(); }

            for (int i = 0; i < processes.Length; i++)
            {
                Process p = processes[i];
                try
                {
                    if (p.Id == selfPid) continue;
                    if (p.SessionId != session) continue;
                    string name = p.ProcessName;
                    if (string.IsNullOrEmpty(name)) continue;
                    if (ProcessPolicy.IsAlwaysProtected(name)) continue;
                    long ws;
                    try { ws = p.WorkingSet64; }
                    catch { continue; }
                    AppMemoryInfo info;
                    if (!byName.TryGetValue(name, out info))
                    {
                        info = new AppMemoryInfo();
                        info.Name = name;
                        try { info.ExecutablePath = p.MainModule.FileName ?? ""; }
                        catch { info.ExecutablePath = ""; }
                        byName[name] = info;
                    }
                    info.WorkingSetBytes += ws;
                    info.ProcessCount++;
                }
                catch { }
                finally
                {
                    try { p.Dispose(); }
                    catch { }
                }
            }

            List<AppMemoryInfo> list = new List<AppMemoryInfo>(byName.Values);
            list.Sort(delegate(AppMemoryInfo a, AppMemoryInfo b)
            {
                int c = b.WorkingSetBytes.CompareTo(a.WorkingSetBytes);
                if (c != 0) return c;
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });
            if (maxCount > 0 && list.Count > maxCount) list = list.GetRange(0, maxCount);
            return list;
        }

        /// <summary>
        /// Detailed per-process inventory of the current session for the running-programs panel.
        /// Protected, system and security processes are included so the user can see how they are classified,
        /// but the UI never offers to kill protected ones.
        /// </summary>
        public static List<RunningProcessInfo> GetRunningProcesses(int maxCount)
        {
            List<RunningProcessInfo> list = new List<RunningProcessInfo>();
            int selfPid = Process.GetCurrentProcess().Id;
            int session = Process.GetCurrentProcess().SessionId;
            HashSet<int> visible = Native.GetVisibleWindowPids();
            Process[] processes;
            try { processes = Process.GetProcesses(); }
            catch { return list; }

            Dictionary<string, string> pathCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < processes.Length; i++)
            {
                Process p = processes[i];
                try
                {
                    int pid = p.Id;
                    if (pid == selfPid) continue;
                    int sess;
                    try { sess = p.SessionId; }
                    catch { continue; }
                    if (sess != session) continue;

                    string name;
                    try { name = p.ProcessName; }
                    catch { continue; }
                    if (string.IsNullOrEmpty(name)) continue;

                    long ws;
                    try { ws = p.WorkingSet64; }
                    catch { ws = 0; }

                    string path;
                    if (!pathCache.TryGetValue(name, out path)) path = "";
                    if (string.IsNullOrEmpty(path))
                    {
                        try
                        {
                            string mp = p.MainModule.FileName;
                            if (!string.IsNullOrEmpty(mp)) { path = mp; pathCache[name] = mp; }
                        }
                        catch { path = ""; }
                    }

                    RunningProcessInfo info = new RunningProcessInfo();
                    info.Pid = pid;
                    info.Name = name;
                    info.WorkingSetBytes = ws;
                    info.SessionId = sess;
                    info.HasVisibleWindow = visible.Contains(pid);
                    info.ExecutablePath = path ?? "";
                    info.Category = ProcessPolicy.ClassifyCategory(name, info.ExecutablePath, info.HasVisibleWindow);
                    list.Add(info);
                }
                catch { }
                finally
                {
                    try { p.Dispose(); }
                    catch { }
                }
            }

            list.Sort(delegate(RunningProcessInfo a, RunningProcessInfo b)
            {
                int c = b.WorkingSetBytes.CompareTo(a.WorkingSetBytes);
                if (c != 0) return c;
                c = string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
                if (c != 0) return c;
                return a.Pid.CompareTo(b.Pid);
            });
            if (maxCount > 0 && list.Count > maxCount) list = list.GetRange(0, maxCount);
            return list;
        }
    }

    internal sealed class RunningProcessInfo
    {
        public int Pid;
        public string Name = "";
        public long WorkingSetBytes;
        public int SessionId;
        public bool HasVisibleWindow;
        public string ExecutablePath = "";
        public ProcessCategory Category;
    }

    internal sealed class AppMemoryInfo
    {
        public string Name;
        public long WorkingSetBytes;
        public int ProcessCount;
        public string ExecutablePath = "";
    }
}
