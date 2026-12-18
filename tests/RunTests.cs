using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using QingFengMem;

internal static class RunTests
{
    private static int passed = 0;
    private static int failed = 0;

    private static void Check(bool condition, string name)
    {
        if (condition) { passed++; Console.WriteLine("PASS  " + name); }
        else { failed++; Console.WriteLine("FAIL  " + name); }
    }

    private static ProcessFacts Facts(int pid, string name, long ws, int session, bool visible, bool critical)
    {
        ProcessFacts f = new ProcessFacts();
        f.Pid = pid;
        f.Name = name;
        f.WorkingSetBytes = ws;
        f.SessionId = session;
        f.HasVisibleWindow = visible;
        f.IsCritical = critical;
        return f;
    }

    private static void TestNormalize()
    {
        Check(ProcessPolicy.NormalizeExclusion("chrome.exe") == "chrome", "normalize strips .exe");
        Check(ProcessPolicy.NormalizeExclusion("  \"QQ.EXE\"  ") == "QQ", "normalize trims quotes and whitespace");
        Check(ProcessPolicy.NormalizeExclusion(@"C:\Program Files\Google\Chrome\Application\chrome.exe") == "chrome", "normalize pasted full path");
        Check(ProcessPolicy.NormalizeExclusion("D:/Apps/My App/app.exe") == "app", "normalize forward-slash path");
        Check(ProcessPolicy.NormalizeExclusion(".exe") == "", "normalize rejects bare .exe");
        Check(ProcessPolicy.NormalizeExclusion("chrome|QQ") == "", "normalize rejects list separators");
        Check(ProcessPolicy.NormalizeExclusion("bad*name") == "", "normalize rejects wildcard");
        Check(ProcessPolicy.NormalizeExclusion(new string('a', 120)) == "", "normalize rejects overlong names");
        Check(ProcessPolicy.NormalizeExclusion("微信") == "微信", "normalize keeps unicode process names");
        Check(ProcessPolicy.NormalizeExclusion("   ") == "", "normalize rejects blank");
    }

    private static void TestProtection()
    {
        string[] mustProtect = new string[] { "System", "Registry", "svchost.exe", "lsass", "csrss", "winlogon",
            "dwm", "explorer", "SearchHost", "RuntimeBroker", "audiodg", "MsMpEng", "SecurityHealthService",
            "360Tray", "HipsDaemon", "zhudongfangyu", "SomeDefenderThing", "vmmemWSL" };
        for (int i = 0; i < mustProtect.Length; i++)
            Check(ProcessPolicy.IsAlwaysProtected(mustProtect[i]), "protected: " + mustProtect[i]);
        string[] mustAllow = new string[] { "chrome", "notepad", "Code", "QQ", "QingFengMem", "steamwebhelper", "my-program" };
        for (int i = 0; i < mustAllow.Length; i++)
            Check(!ProcessPolicy.IsAlwaysProtected(mustAllow[i]), "not protected: " + mustAllow[i]);
    }

    private static void TestClassify()
    {
        DateTime now = new DateTime(2026, 1, 1, 12, 0, 0);
        HashSet<string> ex = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "chrome" };
        Dictionary<string, DateTime> recent = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        recent["Code"] = now.AddMinutes(-3);
        recent["oldapp"] = now.AddMinutes(-30);
        long mb = 1024L * 1024L;

        Check(ProcessPolicy.Classify(Facts(10, "QingFengMem", 200 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.Self, "self is skipped");
        Check(ProcessPolicy.Classify(Facts(11, "svchost", 200 * mb, 0, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.OtherSession, "other session is skipped");
        Check(ProcessPolicy.Classify(Facts(12, "lsass.exe", 200 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.AlwaysProtected, "protected name is skipped");
        Check(ProcessPolicy.Classify(Facts(13, "CHROME.EXE", 200 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.UserExcluded, "user exclusion is case-insensitive and ignores .exe");
        Check(ProcessPolicy.Classify(Facts(14, "browser", 200 * mb, 1, false, false), ex, "BROWSER.EXE", recent, 1, 10, now) == SkipReason.Foreground, "foreground app is skipped");
        Check(ProcessPolicy.Classify(Facts(15, "code.exe", 200 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.RecentActive, "recently active app is skipped");
        Check(ProcessPolicy.Classify(Facts(16, "notepad", 200 * mb, 1, true, false), ex, "browser", recent, 1, 10, now) == SkipReason.VisibleWindow, "app with a visible window is skipped");
        Check(ProcessPolicy.Classify(Facts(17, "helper", 200 * mb, 1, false, true), ex, "browser", recent, 1, 10, now) == SkipReason.Critical, "Windows critical process is skipped");
        Check(ProcessPolicy.Classify(Facts(18, "smallapp", 4 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.Small, "small process is skipped");
        Check(ProcessPolicy.Classify(Facts(19, "oldapp", 200 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.None, "eligible background app is cleaned");
        Check(ProcessPolicy.Classify(Facts(20, "notepad", 16 * mb, 1, false, false), ex, "browser", recent, 1, 10, now) == SkipReason.None, "16 MB threshold is inclusive");
        Check(ProcessPolicy.RecentActiveWindow == TimeSpan.FromMinutes(10), "recent-active protection window is 10 minutes");
    }

    private static void TestLanguage()
    {
        Loc.SetLanguage("zh");
        Check(!Loc.IsEnglish && Loc.T("中文", "English") == "中文", "default UI language is Chinese");
        Loc.SetLanguage("en");
        Check(Loc.IsEnglish && Loc.T("中文", "English") == "English", "English switch selects English strings");
        Check(Loc.F("共 {0} 个", "{0} total", 7) == "7 total", "English format uses invariant culture");
        Loc.SetLanguage("zh");
        Check(Loc.F("共 {0} 个", "{0} total", 7) == "共 7 个", "Chinese format restored");
        Check(Loc.NormalizeLanguage(" en-US ") == "en" && Loc.NormalizeLanguage("EN") == "en", "English language codes normalize");
        Check(Loc.NormalizeLanguage("zh-CN") == "zh" && Loc.NormalizeLanguage(null) == "zh" && Loc.NormalizeLanguage("fr") == "zh", "other codes normalize to Chinese");
        Loc.SetLanguage("zh");
    }

    private static void TestConfig()
    {
        AppConfig c = AppConfig.CreateDefault();
        Check(c.AutoClean && c.IntervalMinutes == 15 && !c.DeepClean && c.MinimizeToTray && c.NotifyOnClean, "default settings");
        Check(!c.DeepPrerequisites, "deep prerequisites default off");
        Check(c.Language == "zh", "default language is Chinese");
        Check(c.AddExclusion("chrome.exe"), "add exclusion normalizes");
        Check(!c.AddExclusion("CHROME"), "duplicate exclusion rejected case-insensitively");
        Check(c.AddExclusion("微信"), "unicode exclusion accepted");
        Check(c.HasExclusion(" Chrome "), "has exclusion normalizes input");
        Check(c.RemoveExclusion("CHROME.EXE") && c.Exclusions.Count == 1, "remove exclusion works");
        Check(c.NormalizeInterval(30) == 30 && c.NormalizeInterval(7) == 15, "interval validation");

        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_test_settings.ini");
        try { if (File.Exists(path)) File.Delete(path); } catch { }
        c.DeepClean = true;
        c.DeepPrerequisites = true;
        c.IntervalMinutes = 30;
        c.AutoClean = false;
        c.HasLastClean = true;
        c.LastCleanUtc = new DateTime(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
        c.LastCleanFreedBytes = 123456789;
        c.LastCleanProcessed = 7;
        c.LastCleanSkipped = 9;
        c.LastCleanDeep = true;
        c.Language = "en-US";
        Check(ConfigStore.SaveTo(path, c), "config saved");
        AppConfig d = ConfigStore.LoadFrom(path);
        Check(d.DeepClean && d.DeepPrerequisites && d.IntervalMinutes == 30 && !d.AutoClean, "config flags roundtrip");
        Check(d.Language == "en", "config language roundtrip normalizes to en");
        Check(File.ReadAllText(path).Contains("DeepPrerequisites=true"), "config stores DeepPrerequisites key");
        Check(d.Exclusions.Count == 1 && d.Exclusions[0] == "微信", "config exclusions roundtrip");
        Check(d.HasLastClean && d.LastCleanFreedBytes == 123456789 && d.LastCleanProcessed == 7 && d.LastCleanSkipped == 9 && d.LastCleanDeep, "config last-clean roundtrip");
        Check(Math.Abs((d.LastCleanUtc - c.LastCleanUtc).TotalSeconds) < 1, "config timestamp roundtrip");
        try { File.Delete(path); } catch { }

        AppConfig defaults = ConfigStore.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_missing_file.ini"));
        Check(defaults.AutoClean && defaults.Exclusions.Count == 0 && !defaults.DeepPrerequisites, "missing config falls back to defaults");

        string legacy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_legacy_settings.ini");
        File.WriteAllText(legacy, "AutoClean=true\nIntervalMinutes=15\nDeepClean=true\nMinimizeToTray=true\nNotifyOnClean=true\nExclusions=\n");
        AppConfig old = ConfigStore.LoadFrom(legacy);
        Check(old.DeepClean && !old.DeepPrerequisites, "v1.1 config loads with prerequisites off until verified");
        try { File.Delete(legacy); } catch { }

        string bad = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_bad_settings.ini");
        File.WriteAllText(bad, "AutoClean=maybe\nIntervalMinutes=999\nLanguage=fr\nExclusions=chrome|bad*name|QQ\n");
        AppConfig parsed = ConfigStore.LoadFrom(bad);
        Check(parsed.AutoClean && parsed.IntervalMinutes == 15, "invalid values fall back safely");
        Check(parsed.Exclusions.Count == 2, "invalid exclusions are dropped on load");
        Check(parsed.Language == "zh", "unknown language falls back to Chinese");
        try { File.Delete(bad); } catch { }
    }

    private static Process StartMemHolder()
    {
        ProcessStartInfo psi = new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName, "--mem-holder");
        psi.UseShellExecute = false;
        psi.RedirectStandardOutput = true;
        psi.CreateNoWindow = true;
        Process p = Process.Start(psi);
        string line = p.StandardOutput.ReadLine();
        if (line != "READY") throw new Exception("memory holder did not become ready: " + line);
        return p;
    }

    private static int MemHolder()
    {
        int sizeMb = 160;
        byte[] block = new byte[sizeMb * 1024 * 1024];
        for (int i = 0; i < block.Length; i += 4096) block[i] = (byte)(i & 0xFF);
        Console.WriteLine("READY");
        Console.Out.Flush();
        Thread.Sleep(120000);
        GC.KeepAlive(block);
        return 0;
    }

    private static void TestRealTrim()
    {
        Process holder = null;
        try
        {
            holder = StartMemHolder();
            holder.Refresh();
            long before = holder.WorkingSet64;
            Check(before > 100L * 1024 * 1024, "test helper allocated > 100 MB working set (" + (before / 1048576) + " MB, sandbox-safe fallback size=" + (before / 1048576) + ")");
            TrimOutcome outcome = Cleaner.TrimPid(holder.Id);
            Check(outcome == TrimOutcome.Trimmed, "TrimPid succeeds on an idle background helper (" + outcome + ")");
            Thread.Sleep(400);
            holder.Refresh();
            long after = holder.WorkingSet64;
            Check(after < before / 2 || after < 32L * 1024 * 1024, "working set drops after trimming (" + (before / 1048576) + " MB -> " + (after / 1048576) + " MB)");
            Check(!holder.HasExited, "trimming never terminates the process");
        }
        catch (Exception ex)
        {
            Check(false, "real trim test threw: " + ex.Message);
        }
        finally
        {
            try { if (holder != null && !holder.HasExited) holder.Kill(); } catch { }
            try { if (holder != null) holder.Dispose(); } catch { }
        }
    }

    private static void TestDeepCleanHelpers()
    {
        Check(Cleaner.DescribeDeepFailure(0) == "", "deep clean success has no error text");
        Check(Cleaner.DescribeDeepFailure(-1).Contains("失败"), "deep clean call failure is explained");
        Check(Cleaner.DescribeDeepFailure(unchecked((int)0xC0000061)).Contains("权限"), "0xC0000061 is explained as missing privilege");
        Check(Cleaner.DescribeDeepFailure(unchecked((int)0xC0000022)).Contains("权限"), "0xC0000022 is explained as missing privilege");
        Check(Cleaner.DescribeDeepFailure(unchecked((int)0x12345678)).Contains("0x12345678"), "unknown deep error includes error code");
        int status;
        bool ok = Cleaner.TryPurgeStandbyList(out status);
        Check(ok == (status == 0), "deep purge result matches NTSTATUS");
        if (!ok) Check(Cleaner.DescribeDeepFailure(status).Length > 0, "failed deep purge carries a user-facing reason");

        Check(Cleaner.DescribeDeepFailure(-2).Contains("特权"), "privilege enable failure is explained");
        Check(Cleaner.DescribeDeepFailure(-3).Contains("管理员"), "missing administrator right is explained");
        int prepStatus;
        bool prepared = Cleaner.TryPrepareDeepPrerequisites(out prepStatus);
        Check(prepared == (prepStatus == 0), "deep prerequisites preparation reports truthful status");
        if (!prepared)
        {
            Check(prepStatus != 0 && Cleaner.DescribeDeepFailure(prepStatus).Length > 0, "failed preparation carries a user-facing reason");
            if (!Cleaner.IsAdministrator()) Check(prepStatus == -3, "non-admin preparation reports -3 without invoking purge");
        }
        else
        {
            Check(Cleaner.IsAdministrator(), "prepared prerequisites imply administrator context");
        }
        Cleaner.RevokeDeepPrivilege();
        Check(true, "revoke deep privilege is callable");
    }

    private static void TestNewV12Helpers()
    {
        List<AppMemoryInfo> more = Cleaner.GetRunningApps(120);
        Check(more != null && more.Count <= 120, "GetRunningApps supports an extended list");
        bool anyPath = false, pathsAreStrings = true;
        for (int i = 0; i < more.Count; i++)
        {
            if (more[i].ExecutablePath == null) pathsAreStrings = false;
            else if (more[i].ExecutablePath.Length > 0) anyPath = true;
        }
        Check(pathsAreStrings && anyPath, "running apps expose executable paths for icon loading");
        Console.WriteLine("      running app entries available for scrolling: " + more.Count);

        string notepad = Environment.ExpandEnvironmentVariables(@"%WINDIR%\System32\notepad.exe");
        if (File.Exists(notepad))
        {
            IntPtr h = Native.ExtractIconHandle(notepad, 32);
            Check(h != IntPtr.Zero, "icon handle extracted from a system executable");
            if (h != IntPtr.Zero) Native.DestroyIcon(h);
        }
        else
        {
            Check(false, "notepad.exe not found for icon extraction test");
        }

        bool statusOk = true;
        try
        {
            StartupManager.IsEnabled();
            StartupManager.IsElevatedTaskEnabled();
            StartupManager.IsRunKeyEnabled();
        }
        catch { statusOk = false; }
        Check(statusOk, "startup status queries are safe");
        try
        {
            Native.TryDisablePrivilege("SeProfileSingleProcessPrivilege");
            Check(true, "privilege disable helper is callable");
        }
        catch { Check(false, "privilege disable helper is callable"); }
    }

    private static void TestV13Safety()
    {
        Check(ProcessPolicy.CategoryLabel(ProcessCategory.Application) == "应用", "category label: application");
        Check(ProcessPolicy.CategoryLabel(ProcessCategory.Background) == "后台", "category label: background");
        Check(ProcessPolicy.CategoryLabel(ProcessCategory.System) == "系统", "category label: system");
        Check(ProcessPolicy.CategoryLabel(ProcessCategory.Security) == "安全", "category label: security");

        Check(ProcessPolicy.IsSecuritySoftware("MsMpEng"), "security classification: Defender");
        Check(ProcessPolicy.IsSecuritySoftware("360Tray"), "security classification: 360");
        Check(ProcessPolicy.IsSecuritySoftware("SomeDefenderThing"), "security classification: fragment");
        Check(!ProcessPolicy.IsSecuritySoftware("chrome"), "security classification: chrome is not security");
        Check(!ProcessPolicy.IsSecuritySoftware("notepad"), "security classification: notepad is not security");
        Check(!ProcessPolicy.IsSecuritySoftware(""), "security classification: blank is false");

        string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        string sysPath = Path.Combine(winDir, "System32", "notepad.exe");
        Check(ProcessPolicy.IsWindowsSystemPath(sysPath), "system path: Windows binary");
        Check(ProcessPolicy.IsWindowsSystemPath(Path.Combine(winDir, "System32", "..", "explorer.exe")), "system path: normalized Windows binary");
        Check(!ProcessPolicy.IsWindowsSystemPath(winDir + "Temp\\fake.exe"), "system path: similar folder prefix rejected");
        Check(!ProcessPolicy.IsWindowsSystemPath(@"C:\Program Files\Test\app.exe"), "system path: user program rejected");
        Check(!ProcessPolicy.IsWindowsSystemPath("app.exe"), "system path: relative path rejected");
        Check(!ProcessPolicy.IsWindowsSystemPath(""), "system path: empty rejected");
        Check(!ProcessPolicy.IsWindowsSystemPath(null), "system path: null rejected");

        Check(ProcessPolicy.ClassifyCategory("MsMpEng", sysPath, true) == ProcessCategory.Security, "category: security wins");
        Check(ProcessPolicy.ClassifyCategory("svchost", sysPath, false) == ProcessCategory.System, "category: protected name is system");
        Check(ProcessPolicy.ClassifyCategory("notepad", sysPath, true) == ProcessCategory.System, "category: Windows binary is system");
        Check(ProcessPolicy.ClassifyCategory("chrome", @"C:\Program Files\Google\Chrome\Application\chrome.exe", true) == ProcessCategory.Application, "category: visible app");
        Check(ProcessPolicy.ClassifyCategory("chrome", @"C:\Program Files\Google\Chrome\Application\chrome.exe", false) == ProcessCategory.Background, "category: hidden app");

        long mb = 1024L * 1024L;
        HashSet<string> ex = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "chrome" };
        Check(ProcessPolicy.ClassifyForKill(Facts(1, "svchost", 100 * mb, 1, false, false), ex, 1, 10) == SkipReason.AlwaysProtected, "kill gate: protected name blocked");
        Check(ProcessPolicy.ClassifyForKill(Facts(2, "QingFengMem", 50 * mb, 1, true, false), ex, 1, 2) == SkipReason.Self, "kill gate: self blocked");
        Check(ProcessPolicy.ClassifyForKill(Facts(3, "CHROME.EXE", 50 * mb, 1, true, false), ex, 1, 10) == SkipReason.UserExcluded, "kill gate: exclusion blocked");
        Check(ProcessPolicy.ClassifyForKill(Facts(4, "chrome", 50 * mb, 0, true, false), ex, 1, 10) == SkipReason.OtherSession, "kill gate: other session blocked");
        Check(ProcessPolicy.ClassifyForKill(Facts(5, "helper", 50 * mb, 1, true, true), ex, 1, 10) == SkipReason.Critical, "kill gate: critical process blocked");
        Check(ProcessPolicy.ClassifyForKill(Facts(6, "notepad", 4 * mb, 1, true, false), ex, 1, 10) == SkipReason.None, "kill gate: foreground, visible, small ordinary app is killable");

        string appPath = @"C:\Program Files\Vendor\app.exe";
        Check(ProcessPolicy.IsSafeKillTarget(Facts(7, "app", 50 * mb, 1, true, false), appPath, ex, 1, 10), "final gate: ordinary app allowed");
        Check(!ProcessPolicy.IsSafeKillTarget(Facts(8, "app", 50 * mb, 1, true, false), sysPath, ex, 1, 10), "final gate: Windows path blocked");
        Check(!ProcessPolicy.IsSafeKillTarget(Facts(9, "app", 50 * mb, 1, true, false), "", ex, 1, 10), "final gate: missing path blocked");
        Check(!ProcessPolicy.IsSafeKillTarget(Facts(10, "app", 50 * mb, 1, true, false), appPath, ex, 1, 10), "final gate: self PID blocked");
        Check(!ProcessPolicy.IsSafeKillTarget(Facts(11, "chrome", 50 * mb, 1, true, false), appPath, ex, 1, 10), "final gate: excluded app blocked");
        Check(!ProcessPolicy.IsSafeKillTarget(Facts(12, "svchost", 50 * mb, 1, true, false), appPath, ex, 1, 10), "final gate: protected name blocked");
        Check(!ProcessPolicy.IsSafeKillTarget(Facts(13, "app", 50 * mb, 1, true, false), Path.Combine(winDir, "Temp", "fake.exe"), ex, 1, 10), "final gate: Windows temp path blocked");

        AppConfig c = AppConfig.CreateDefault();
        Check(!c.KillNonExcluded && c.LastCleanTerminated == 0, "kill mode and terminated counter default off/zero");
        c.KillNonExcluded = true;
        c.LastCleanTerminated = 12;
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_test_kill_settings.ini");
        try { if (File.Exists(path)) File.Delete(path); } catch { }
        Check(ConfigStore.SaveTo(path, c), "kill settings saved");
        AppConfig loaded = ConfigStore.LoadFrom(path);
        Check(loaded.KillNonExcluded && loaded.LastCleanTerminated == 12, "kill settings roundtrip");
        Check(File.ReadAllText(path).Contains("KillNonExcluded=true") && File.ReadAllText(path).Contains("LastCleanTerminated=12"), "kill settings stored under keys");
        try { File.Delete(path); } catch { }

        List<RunningProcessInfo> running = Cleaner.GetRunningProcesses(0);
        bool ok = running != null && running.Count > 0;
        int sessionId = Process.GetCurrentProcess().SessionId;
        if (ok)
        {
            for (int i = 0; i < running.Count; i++)
            {
                if (running[i] == null || string.IsNullOrEmpty(running[i].Name)) ok = false;
                else if (running[i].SessionId != sessionId) ok = false;
                else if (running[i].Category != ProcessCategory.Application && running[i].Category != ProcessCategory.Background &&
                         running[i].Category != ProcessCategory.System && running[i].Category != ProcessCategory.Security) ok = false;
                if (i > 0 && running[i - 1].WorkingSetBytes < running[i].WorkingSetBytes) ok = false;
            }
        }
        Check(ok, "running process list exposes sorted current-session processes with valid categories");
        Console.WriteLine("      running process entries: " + (running == null ? 0 : running.Count));
    }

    private static void TestRealTerminate()
    {
        Process holder = null;
        try
        {
            holder = StartMemHolder();
            TerminateOutcome outcome = Cleaner.TerminatePid(holder.Id);
            Check(outcome == TerminateOutcome.Terminated, "TerminatePid ends a test-owned helper (" + outcome + ")");
            Check(holder.WaitForExit(1500) && holder.HasExited, "terminated test helper exits");
            Check(holder.ExitCode == 1, "terminated helper exit code is 1");
            Check(Cleaner.TerminatePid(int.MaxValue) == TerminateOutcome.OpenFailed, "TerminatePid reports missing process as OpenFailed");
        }
        catch (Exception ex)
        {
            Check(false, "real terminate test threw: " + ex.Message);
        }
        finally
        {
            try { if (holder != null && !holder.HasExited) holder.Kill(); } catch { }
            try { if (holder != null) holder.Dispose(); } catch { }
        }
    }

    private static void TestRunningApps()
    {
        List<AppMemoryInfo> apps = Cleaner.GetRunningApps(10);
        Check(apps != null && apps.Count <= 10, "GetRunningApps respects the limit");
        bool sorted = true, nonEmpty = true, noProtected = true;
        for (int i = 0; i < apps.Count; i++)
        {
            if (string.IsNullOrEmpty(apps[i].Name)) nonEmpty = false;
            if (ProcessPolicy.IsAlwaysProtected(apps[i].Name)) noProtected = false;
            if (i > 0 && apps[i - 1].WorkingSetBytes < apps[i].WorkingSetBytes) sorted = false;
        }
        Check(sorted, "running apps are sorted by memory");
        Check(nonEmpty && noProtected, "running apps carry names and exclude protected processes");
        if (apps.Count > 0) Console.WriteLine("      top app: " + apps[0].Name + " " + FormatUtil.FormatBytes(apps[0].WorkingSetBytes));
    }

    private static void TestFormat()
    {
        Check(FormatUtil.FormatBytes(0) == "0 MB", "format zero");
        Check(FormatUtil.FormatBytes(5L * 1024 * 1024 * 1024) == "5 GB", "format GB");
        Check(FormatUtil.FormatBytes(1536L * 1024 * 1024) == "1.5 GB", "format fractional GB");
        Check(FormatUtil.FormatBytes(512L * 1024 * 1024) == "512 MB", "format MB");
        Check(FormatUtil.FormatBytes(1024L * 1024L) == "1 MB", "format 1 MB");
        Check(FormatUtil.FormatGaugeGb(16UL * 1024 * 1024 * 1024) == "16.0 GB", "format gauge GB");
    }


    private static void TestV2Features()
    {

        AppConfig c = AppConfig.CreateDefault();
        Check(c.AutoUpdateCheck && !c.NoticeAccepted, "v2 defaults: auto update on, notice not accepted");
        Check(c.ThemePreset == "teal" && c.AccentColor.Length == 0 && c.BackgroundImage.Length == 0, "v2 defaults: teal theme, no custom accent/background");
        Check(c.UiStyle == "classic" && c.AppearanceMode == "auto", "v2.1 defaults: classic style, auto appearance");
        c.AutoUpdateCheck = false;
        c.NoticeAccepted = true;
        c.ThemePreset = "violet";
        c.AccentColor = "#8B5CF6";
        c.BackgroundImage = "bg.jpg";
        c.UiStyle = "frosted";
        c.AppearanceMode = "dark";
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_test_v2_settings.ini");
        try { if (File.Exists(path)) File.Delete(path); } catch { }
        Check(ConfigStore.SaveTo(path, c), "v2 config saved");
        AppConfig d = ConfigStore.LoadFrom(path);
        Check(!d.AutoUpdateCheck && d.NoticeAccepted, "v2 config: update/notice roundtrip");
        Check(d.ThemePreset == "violet" && d.AccentColor == "#8B5CF6" && d.BackgroundImage == "bg.jpg", "v2 config: theme fields roundtrip");
        Check(d.UiStyle == "frosted" && d.AppearanceMode == "dark", "v2.1 config: UI style and appearance roundtrip");
        try { File.Delete(path); } catch { }

        Check(ThemeManager.Styles.Length == 4 && ThemeManager.Appearances.Length == 3, "v2.1: 4 UI styles and 3 appearance modes");
        Check(ThemeManager.NormalizeStyle("LIQUID") == "liquid", "v2.1: normalize liquid style");
        Check(ThemeManager.NormalizeStyle("unknown") == "classic", "v2.1: invalid style falls back to classic");
        Check(ThemeManager.NormalizeAppearance("Day") == "auto", "v2.1: invalid appearance falls back to auto");
        Check(ThemeManager.StyleLabel("frosted", false) == "磨砂玻璃" && ThemeManager.StyleLabel("minimal", true) == "Minimal", "v2.1: style labels zh/en");
        Check(ThemeManager.AppearanceLabel("dark", false) == "夜晚" && ThemeManager.AppearanceLabel("auto", true) == "Auto", "v2.1: appearance labels zh/en");
        Check(ThemeManager.ResolveDark("dark") && !ThemeManager.ResolveDark("light"), "v2.1: explicit appearance resolution");
        ThemeManager.Apply("teal", "", false, "liquid", "dark");
        Check(UiTheme.IsDark && UiTheme.Style == "liquid", "v2.1: dark liquid palette applied");
        ThemeManager.Apply("ocean", "", false, "frosted", "light");
        Check(!UiTheme.IsDark && UiTheme.Style == "frosted", "v2.1: light frosted palette applied");
        ThemeManager.Apply("teal", "", false, "classic", "auto");
    }

    private static void TestV22Features()
    {
        // Easter egg code normalization

        // Window opacity clamping
        Check(AppConfig.ClampOpacity(-5) == 0 && AppConfig.ClampOpacity(150) == 100 && AppConfig.ClampOpacity(37) == 37, "v2.2: opacity clamps to 0-100");

        // Endfield style is hidden from the visible styles list, but normalizes and labels
        Check(ThemeManager.Styles.Length == 4, "v2.2: visible styles unchanged (Endfield hidden)");
        Check(ThemeManager.NormalizeStyle("EndField") == "endfield", "v2.2: endfield style normalizes");
        Check(ThemeManager.StyleLabel("endfield", false) == "终末地" && ThemeManager.StyleLabel("endfield", true) == "Endfield", "v2.2: endfield labels zh/en");
        ThemeManager.Apply("graphite", "", false, "endfield", "dark");
        Check(UiTheme.Style == "endfield" && UiTheme.Endfield && UiTheme.IsDark, "v2.2: endfield palette applied");
        Check(UiTheme.Accent.R == 255 && UiTheme.Accent.G == 210 && UiTheme.Accent.B == 0, "v2.2: endfield signal yellow accent");
        Check(UiTheme.OnAccent.R < 40 && UiTheme.OnAccent.G < 40 && UiTheme.OnAccent.B < 40, "v2.2: endfield dark text on accent");
        ThemeManager.Apply("teal", "", false, "classic", "auto");
        Check(!UiTheme.Endfield && UiTheme.OnAccent == System.Drawing.Color.White, "v2.2: classic palette clears endfield flags");

        // Config roundtrip for opacity and unlock flag
        AppConfig c = AppConfig.CreateDefault();
        Check(c.WindowOpacity == 100 && !c.EndfieldUnlocked && c.UiStyle == "classic", "v2.2 defaults: opacity 100, endfield locked, classic");
        c.WindowOpacity = 45;
        c.EndfieldUnlocked = true;
        c.UiStyle = "endfield";
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_test_v22_settings.ini");
        try { if (File.Exists(path)) File.Delete(path); } catch { }
        Check(ConfigStore.SaveTo(path, c), "v2.2 config saved");
        AppConfig d = ConfigStore.LoadFrom(path);
        Check(d.WindowOpacity == 45 && d.EndfieldUnlocked && d.UiStyle == "endfield", "v2.2 config: opacity/unlock/endfield roundtrip");
        try { File.Delete(path); } catch { }

        // Locked config cannot smuggle the hidden style
        string locked = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_test_v22_locked.ini");
        File.WriteAllText(locked, "UiStyle=endfield\nEndfieldUnlocked=false\nWindowOpacity=999\n");
        AppConfig l = ConfigStore.LoadFrom(locked);
        Check(l.UiStyle == "classic" && !l.EndfieldUnlocked && l.WindowOpacity == 100, "v2.2: locked endfield and out-of-range opacity fall back safely");
        try { File.Delete(locked); } catch { }

        // Second download resource constants
        Check(EditionInfo.Version == "2.4.0", "v2.3: version bumped");
    }

    private static void TestV23Features()
    {
        // Card-alpha clamping (v2.3: card background opacity, not window opacity).
        UiTheme.SetCardAlpha(2.0f);
        Check(Math.Abs(UiTheme.CardAlpha - 1.0f) < 0.001f, "v2.3: card alpha clamps high to 1.0");
        UiTheme.SetCardAlpha(-1f);
        Check(Math.Abs(UiTheme.CardAlpha - 0.35f) < 0.001f, "v2.3: card alpha clamps low to 0.35");
        Check(UiTheme.Card.A < 255 && UiTheme.CardGradTop.A < 255, "v2.3: card colors become translucent");
        UiTheme.SetCardAlpha(1.0f);
        Check(UiTheme.Card.A == 255 && Math.Abs(UiTheme.CardAlpha - 1.0f) < 0.001f, "v2.3: card alpha restore makes cards opaque");

        // Resize infrastructure geometry and copy because the form cannot be unit-tested headless.
        Check(Native.WmNcHitTest == 0x0084 && Native.HtBottomRight == 17, "v2.3: WM_NCHITTEST resize constants present");
        Check(Native.WsThickFrame == 0x00040000, "v2.3: WS_THICKFRAME resize style present");

        // v2.3.1 fix: background geometry must be computed in design space so resizing
        // does not break the image/clip/tint alignment.
        System.Drawing.RectangleF dc = UiTheme.DesignContentRect(1.75f);
        Check(Math.Abs(dc.X - UiTheme.SidebarW * 1.75f) < 0.001f &&
              Math.Abs(dc.Width - (UiTheme.W - UiTheme.SidebarW) * 1.75f) < 0.001f &&
              Math.Abs(dc.Height - UiTheme.H * 1.75f) < 0.001f,
              "v2.3.1: content rect stays in design coordinates at any scale");
        System.Drawing.RectangleF coverWide = UiTheme.CoverRect(dc, 1920, 1080);
        Check(coverWide.Width >= dc.Width - 0.001f && coverWide.Height >= dc.Height - 0.001f &&
              Math.Abs((coverWide.X + coverWide.Width / 2f) - (dc.X + dc.Width / 2f)) < 0.01f,
              "v2.3.1: wide background center-crops to cover content");
        System.Drawing.RectangleF coverTall = UiTheme.CoverRect(dc, 800, 1600);
        Check(coverTall.Width >= dc.Width - 0.001f && coverTall.Height >= dc.Height - 0.001f &&
              Math.Abs((coverTall.Y + coverTall.Height / 2f) - (dc.Y + dc.Height / 2f)) < 0.01f,
              "v2.3.1: tall background center-crops to cover content");

        // Update-page localization helpers operate on translations available in normal code.
        Loc.SetLanguage("zh");
        Check(Loc.T("更新", "Updates") == "更新", "v2.3: Chinese update label");
        Loc.SetLanguage("en");
        Check(Loc.T("更新", "Updates") == "Updates", "v2.3: English update label");
        Loc.SetLanguage("zh");
    }

    private static void TestV24Features()
    {
        // v2.4: every icon switches to the tactical Endfield glyph set with the palette.
        UiTheme.SetPalette(System.Drawing.Color.White, System.Drawing.Color.Black, System.Drawing.Color.Black,
            System.Drawing.Color.FromArgb(255, 210, 0), false, "endfield", true);
        Check(Icons.Tactical && UiTheme.Endfield, "v2.4: Endfield palette enables tactical icons");
        UiTheme.SetPalette(System.Drawing.Color.White, System.Drawing.Color.Black, System.Drawing.Color.Black,
            System.Drawing.Color.FromArgb(14, 164, 127), false, "liquid", false);
        Check(!Icons.Tactical && !UiTheme.Endfield, "v2.4: leaving Endfield restores normal icons");

        // v2.4: glass styles remain valid and render without throwing into a bitmap.
        string[] styles = { "liquid", "frosted", "minimal", "classic" };
        for (int i = 0; i < styles.Length; i++)
        {
            UiTheme.SetPalette(System.Drawing.Color.White, System.Drawing.Color.Black, System.Drawing.Color.Black,
                System.Drawing.Color.FromArgb(14, 164, 127), false, styles[i], i % 2 == 0);
            using (System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(240, 120))
            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
            {
                UiTheme.DrawCard(g, new System.Drawing.RectangleF(10, 10, 200, 80), 14f, 1f);
                UiTheme.DrawBackdrop(g, new System.Drawing.RectangleF(0, 0, 240, 120), 1f);
            }
        }
        Check(true, "v2.4: liquid/frosted/minimal/classic glass styles render without error");

        Check(EditionInfo.Version == "2.4.0", "v2.4: version bumped");
        Check(EditionInfo.FullExeBytes == 332800, "v2.4: full edition size contract is exactly 325 KB (332800 bytes)");
        UiTheme.SetPalette(System.Drawing.Color.White, System.Drawing.Color.Black, System.Drawing.Color.Black,
            System.Drawing.Color.FromArgb(14, 164, 127), false, "classic", false);
    }

    private static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--mem-holder") return MemHolder();
        Console.WriteLine("== LI清 test suite ==");
        TestNormalize();
        TestProtection();
        TestClassify();
        TestLanguage();
        TestConfig();
        TestFormat();
        TestRunningApps();
        TestDeepCleanHelpers();
        TestNewV12Helpers();
        TestV13Safety();
        TestV2Features();
        TestV22Features();
        TestV23Features();
        TestV24Features();
        TestRealTerminate();
        TestRealTrim();
        Console.WriteLine("== Result: " + passed + " passed, " + failed + " failed ==");
        return failed == 0 ? 0 : 1;
    }
}
