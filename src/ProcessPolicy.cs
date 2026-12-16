using System;
using System.Collections.Generic;
using System.IO;

namespace QingFengMem
{
    internal enum SkipReason
    {
        None = 0,
        Self,
        OtherSession,
        AlwaysProtected,
        UserExcluded,
        Foreground,
        RecentActive,
        VisibleWindow,
        Critical,
        Small,
        Inaccessible
    }

    internal enum ProcessCategory
    {
        Application = 0,
        Background = 1,
        System = 2,
        Security = 3
    }

    internal sealed class ProcessFacts
    {
        public int Pid;
        public int SessionId;
        public string Name;
        public long WorkingSetBytes;
        public bool HasVisibleWindow;
        public bool IsCritical;
    }

    /// <summary>
    /// Pure, deterministic safety rules. Keeping this separate from the Win32 calls
    /// makes the "never touch important / in-use processes" contract directly testable.
    /// </summary>
    internal static class ProcessPolicy
    {
        public const long MinWorkingSetBytes = 16L * 1024L * 1024L;
        public static readonly TimeSpan RecentActiveWindow = TimeSpan.FromMinutes(10);

        private static readonly HashSet<string> ProtectedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Kernel, session manager and core services
            "system", "idle", "registry", "memory compression", "memcompression", "secure system",
            "smss", "csrss", "wininit", "services", "lsass", "winlogon", "logonui", "fontdrvhost",
            "dwm", "svchost", "sihost", "wudfhost", "spoolsv", "taskhostw", "taskhost", "audiodg",
            "consent", "wmiapsrv", "lsaiso", "keyiso", "vaultsvc", "samss", "lsm", "wlanext",
            // Shell, input and search: trimming these makes Windows feel broken
            "explorer", "shellexperiencehost", "startmenuexperiencehost", "searchhost", "searchapp",
            "searchindexer", "searchprotocolhost", "searchfilterhost", "runtimebroker",
            "applicationframehost", "systemsettings", "lockapp", "textinputhost", "inputapp", "ctfmon",
            "dllhost", "conhost",
            // Built-in security
            "msmpeng", "nissrv", "mpdefendercore", "securityhealthservice", "securityhealthsystray",
            "securityhealthhost", "sgrmbroker", "sgrmagent", "wsc_proxy", "smartscreen",
            // Virtualization / WSL backends
            "vmms", "vmwp", "vmmem", "vmmemwsl",
            // Common third-party security suites (Chinese and international)
            "360tray", "360safe", "360sd", "360rp", "zhudongfangyu", "qhsafetray", "qhsafe",
            "360qpesv", "usysdiag", "wsctrl", "hipsdaemon", "hipstray",
            "avp", "avpui", "kavfs", "ekrn", "egui", "bdagent", "vsserv", "ccsvchst", "avguard",
            "avgnt", "avcenter", "qqpctray", "qqpcmgr", "qqpcrtp", "qqpcreal"
        };

        private static readonly string[] ProtectedFragments = new string[]
        {
            "defender", "securityhealth", "huorong", "zhudongfangyu", "kaspersky", "bitdefender",
            "nortonsecurity", "mcafee", "avast", "avgui", "avguard", "360tray", "360safe", "usysdiag"
        };

        // Extra security software names used for classification. IsAlwaysProtected also
        // consults these lists, so a product added here is protected from trimming and killing.
        private static readonly HashSet<string> SecurityNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "msmpeng", "nissrv", "mpdefendercore", "securityhealthservice", "securityhealthsystray",
            "securityhealthhost", "sgrmbroker", "sgrmagent", "wsc_proxy", "smartscreen", "vsserv",
            "bdagent", "ekrn", "egui", "avp", "avpui", "qqpctray", "qqpcmgr", "qhsafe", "qhsafetray",
            "360tray", "360sd", "360rp", "360qpesv", "usysdiag", "hipsdaemon", "hipstray", "wsctrl",
            "zhudongfangyu", "cfp", "fsav", "fsdfw", "fsui", "fsnett", "sophosclean", "sophoshealth",
            "csagent", "csfalconservice", "sentinelagent", "sentinelone", "cb", "cbdefense",
            "savservice", "savprogress", "sophosms", "avastsvc", "avastui", "avgnt", "avcenter"
        };

        private static readonly string[] SecurityFragments = new string[]
        {
            "defender", "securityhealth", "mpdefender", "huorong", "火绒", "zhudongfangyu", "kaspersky",
            "bitdefender", "nortonsecurity", "norton", "mcafee", "avast", "avgui", "avguard",
            "360tray", "360safe", "360sd", "360rp", "usysdiag", "qhsafe", "qqpcmgr", "qqpctray",
            "sophos", "crowdstrike", "sentinelone", "carbonblack", "eset", "nod32", "drweb",
            "windowsdefender", "wsc_proxy", "smartscreen", "adguard", "adaware", "malwarebytes"
        };

        public static string CategoryLabel(ProcessCategory category)
        {
            switch (category)
            {
                case ProcessCategory.Application: return Loc.T("应用", "App");
                case ProcessCategory.Background: return Loc.T("后台", "BG");
                case ProcessCategory.System: return Loc.T("系统", "Sys");
                case ProcessCategory.Security: return Loc.T("安全", "Sec");
                default: return Loc.T("程序", "App");
            }
        }

        public static bool IsSecuritySoftware(string processName)
        {
            string name = NormalizeForMatch(processName);
            if (name.Length == 0) return false;
            if (SecurityNames.Contains(name)) return true;
            for (int i = 0; i < SecurityFragments.Length; i++)
            {
                if (name.IndexOf(SecurityFragments[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        public static bool IsWindowsSystemPath(string executablePath)
        {
            if (string.IsNullOrEmpty(executablePath)) return false;
            try
            {
                string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                if (string.IsNullOrEmpty(windows)) return false;
                string p = executablePath.Trim().Trim('"');
                if (p.Length == 0 || !Path.IsPathRooted(p)) return false;
                string root = Path.GetFullPath(windows).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                string full = Path.GetFullPath(p);
                return full.StartsWith(root, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static ProcessCategory ClassifyCategory(string processName, string executablePath, bool hasVisibleWindow)
        {
            if (IsSecuritySoftware(processName)) return ProcessCategory.Security;
            if (IsAlwaysProtected(processName) || IsWindowsSystemPath(executablePath)) return ProcessCategory.System;
            if (hasVisibleWindow) return ProcessCategory.Application;
            return ProcessCategory.Background;
        }

        /// <summary>Fast pre-filter for kill mode. Foreground, recent and small do not protect a process here.</summary>
        public static SkipReason ClassifyForKill(ProcessFacts p, ISet<string> exclusions, int currentSessionId, int selfPid)
        {
            if (p == null) return SkipReason.Inaccessible;
            string name = NormalizeForMatch(p.Name);
            if (p.Pid == selfPid) return SkipReason.Self;
            if (p.SessionId != currentSessionId) return SkipReason.OtherSession;
            if (IsAlwaysProtected(name)) return SkipReason.AlwaysProtected;
            if (exclusions != null && name.Length > 0 && exclusions.Contains(name))
                return SkipReason.UserExcluded;
            if (p.IsCritical) return SkipReason.Critical;
            return SkipReason.None;
        }

        /// <summary>
        /// Final safety gate before terminating a process. Windows system binaries, security
        /// software, protected names, excluded names, other sessions and this tool itself are never kill targets.
        /// </summary>
        public static bool IsSafeKillTarget(ProcessFacts p, string executablePath, ISet<string> exclusions, int currentSessionId, int selfPid)
        {
            if (p == null) return false;
            SkipReason reason = ClassifyForKill(p, exclusions, currentSessionId, selfPid);
            if (reason != SkipReason.None) return false;
            if (string.IsNullOrEmpty(executablePath)) return false;
            if (IsWindowsSystemPath(executablePath)) return false;
            return true;
        }

        public static string NormalizeExclusion(string input)
        {
            if (input == null) return "";
            string s = input.Trim().Trim('"');
            if (s.Length == 0) return "";
            // If a full path was pasted, keep only the executable name.
            if (s.IndexOf('\\') >= 0 || s.IndexOf('/') >= 0)
            {
                try { s = Path.GetFileName(s.Replace('/', '\\')); }
                catch { return ""; }
            }
            if (s.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(0, s.Length - 4);
            s = s.Trim();
            if (s.Length == 0 || s.Length > 100) return "";
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] < 32) return "";
            }
            if (s.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) return "";
            return s;
        }

        public static bool IsAlwaysProtected(string processName)
        {
            string name = NormalizeForMatch(processName);
            if (name.Length == 0) return false;
            if (ProtectedNames.Contains(name)) return true;
            if (IsSecuritySoftware(name)) return true;
            for (int i = 0; i < ProtectedFragments.Length; i++)
            {
                if (name.IndexOf(ProtectedFragments[i], StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        private static string NormalizeForMatch(string name)
        {
            if (name == null) return "";
            string s = name.Trim();
            if (s.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(0, s.Length - 4);
            return s;
        }

        public static SkipReason Classify(
            ProcessFacts p,
            ISet<string> exclusions,
            string foregroundName,
            IDictionary<string, DateTime> recentActive,
            int currentSessionId,
            int selfPid,
            DateTime now)
        {
            if (p == null) return SkipReason.Inaccessible;
            string name = NormalizeForMatch(p.Name);
            if (p.Pid == selfPid) return SkipReason.Self;
            if (p.SessionId != currentSessionId) return SkipReason.OtherSession;
            if (IsAlwaysProtected(name)) return SkipReason.AlwaysProtected;
            if (exclusions != null && name.Length > 0 && exclusions.Contains(name))
                return SkipReason.UserExcluded;
            if (name.Length > 0 && foregroundName != null &&
                string.Equals(name, NormalizeForMatch(foregroundName), StringComparison.OrdinalIgnoreCase))
                return SkipReason.Foreground;
            if (name.Length > 0 && recentActive != null)
            {
                DateTime last;
                if (recentActive.TryGetValue(name, out last) && now - last < RecentActiveWindow)
                    return SkipReason.RecentActive;
            }
            if (p.HasVisibleWindow) return SkipReason.VisibleWindow;
            if (p.IsCritical) return SkipReason.Critical;
            if (p.WorkingSetBytes < MinWorkingSetBytes) return SkipReason.Small;
            return SkipReason.None;
        }

        public static bool IsActiveReason(SkipReason reason)
        {
            return reason == SkipReason.Foreground || reason == SkipReason.RecentActive ||
                   reason == SkipReason.VisibleWindow;
        }

        public static bool IsProtectionReason(SkipReason reason)
        {
            return reason == SkipReason.AlwaysProtected || reason == SkipReason.Critical ||
                   reason == SkipReason.OtherSession;
        }
    }
}
