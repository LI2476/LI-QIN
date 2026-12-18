using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace QingFengMem
{
    internal sealed class AppConfig
    {
        public static readonly int[] AllowedIntervals = new int[] { 5, 15, 30, 60 };

        public bool AutoClean = true;
        public int IntervalMinutes = 15;
        public bool DeepClean = false;
        public bool DeepPrerequisites = false;
        public bool MinimizeToTray = true;
        public bool NotifyOnClean = true;
        public bool KillNonExcluded = false;
        public string Language = "zh";
        public bool AutoUpdateCheck = true;
        public bool NoticeAccepted = false;
        public string ThemePreset = "teal";
        public string AccentColor = "";
        public string BackgroundImage = "";
        public string UiStyle = "classic";
        public string AppearanceMode = "auto";
        public int WindowOpacity = 100;
        public bool EndfieldUnlocked = false;
        public List<string> Exclusions = new List<string>();

        public bool HasLastClean = false;
        public DateTime LastCleanUtc = DateTime.MinValue;
        public long LastCleanFreedBytes = 0;
        public int LastCleanProcessed = 0;
        public int LastCleanSkipped = 0;
        public int LastCleanTerminated = 0;
        public bool LastCleanDeep = false;

        public static AppConfig CreateDefault()
        {
            return new AppConfig();
        }

        public bool HasExclusion(string name)
        {
            string normalized = ProcessPolicy.NormalizeExclusion(name);
            if (normalized.Length == 0) return false;
            for (int i = 0; i < Exclusions.Count; i++)
            {
                if (string.Equals(ProcessPolicy.NormalizeExclusion(Exclusions[i]), normalized, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public bool AddExclusion(string name)
        {
            string normalized = ProcessPolicy.NormalizeExclusion(name);
            if (normalized.Length == 0 || HasExclusion(normalized)) return false;
            Exclusions.Add(normalized);
            return true;
        }

        public bool RemoveExclusion(string name)
        {
            string normalized = ProcessPolicy.NormalizeExclusion(name);
            for (int i = 0; i < Exclusions.Count; i++)
            {
                if (string.Equals(ProcessPolicy.NormalizeExclusion(Exclusions[i]), normalized, StringComparison.OrdinalIgnoreCase))
                {
                    Exclusions.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public static int ClampOpacity(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }

        public int NormalizeInterval(int minutes)
        {
            for (int i = 0; i < AllowedIntervals.Length; i++)
            {
                if (AllowedIntervals[i] == minutes) return minutes;
            }
            return 15;
        }
    }

    internal static class ConfigStore
    {
        private static string storageDirectory = null;

        /// <summary>
        /// Prefers %APPDATA%\QingFengMem. If that location is blocked (locked-down
        /// machine, sandbox or portable use), falls back to a "data" folder next to the exe.
        /// </summary>
        public static string ConfigDirectory
        {
            get { return ResolveStorageDirectory(); }
        }

        public static string ConfigPath
        {
            get { return Path.Combine(ResolveStorageDirectory(), "settings.ini"); }
        }

        public static string LogPath
        {
            get { return Path.Combine(ResolveStorageDirectory(), "clean.log"); }
        }

        private static string ResolveStorageDirectory()
        {
            if (storageDirectory != null) return storageDirectory;

            string appData;
            try
            {
                appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LI清");
            }
            catch { appData = ""; }

            if (appData.Length > 0 && CanWriteDirectory(appData))
            {
                TryMigrateLegacyConfig(appData);
                storageDirectory = appData;
                return storageDirectory;
            }

            string portable = "";
            try { portable = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data"); }
            catch { portable = ""; }
            if (portable.Length > 0 && CanWriteDirectory(portable))
            {
                storageDirectory = portable;
                return storageDirectory;
            }

            storageDirectory = appData.Length > 0 ? appData : Path.GetTempPath();
            return storageDirectory;
        }

        private static void TryMigrateLegacyConfig(string newDir)
        {
            try
            {
                string legacyDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QingFengMem");
                string legacy = Path.Combine(legacyDir, "settings.ini");
                string target = Path.Combine(newDir, "settings.ini");
                if (!File.Exists(target) && File.Exists(legacy))
                    File.Copy(legacy, target, false);
            }
            catch { }
        }

        private static bool CanWriteDirectory(string dir)
        {
            string probe = Path.Combine(dir, ".write-test-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return true;
            }
            catch
            {
                try { if (File.Exists(probe)) File.Delete(probe); }
                catch { }
                return false;
            }
        }

        public static AppConfig Load()
        {
            return LoadFrom(ConfigPath);
        }

        public static AppConfig LoadFrom(string path)
        {
            AppConfig config = AppConfig.CreateDefault();
            try
            {
                if (!File.Exists(path)) return config;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (line == null) continue;
                    line = line.Trim();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string value = line.Substring(eq + 1).Trim();
                    map[key] = value;
                }

                config.AutoClean = ReadBool(map, "AutoClean", true);
                config.IntervalMinutes = ReadInt(map, "IntervalMinutes", 15);
                config.IntervalMinutes = config.NormalizeInterval(config.IntervalMinutes);
                config.DeepClean = ReadBool(map, "DeepClean", false);
                config.DeepPrerequisites = ReadBool(map, "DeepPrerequisites", false);
                config.MinimizeToTray = ReadBool(map, "MinimizeToTray", true);
                config.NotifyOnClean = ReadBool(map, "NotifyOnClean", true);
                config.KillNonExcluded = ReadBool(map, "KillNonExcluded", false);
                string lang;
                config.Language = map.TryGetValue("Language", out lang) ? Loc.NormalizeLanguage(lang) : "zh";
                config.AutoUpdateCheck = ReadBool(map, "AutoUpdateCheck", true);
                config.NoticeAccepted = ReadBool(map, "NoticeAccepted", false);
                string theme;
                config.ThemePreset = map.TryGetValue("ThemePreset", out theme) ? ThemeManager.NormalizePreset(theme) : "teal";
                string accent;
                config.AccentColor = map.TryGetValue("AccentColor", out accent) ? ThemeManager.NormalizeAccent(accent) : "";
                string bg;
                config.BackgroundImage = map.TryGetValue("BackgroundImage", out bg) ? (bg ?? "").Trim() : "";
                string uiStyle;
                config.UiStyle = map.TryGetValue("UiStyle", out uiStyle) ? ThemeManager.NormalizeStyle(uiStyle) : "classic";
                string appearanceMode;
                config.AppearanceMode = map.TryGetValue("AppearanceMode", out appearanceMode) ? ThemeManager.NormalizeAppearance(appearanceMode) : "auto";
                config.WindowOpacity = AppConfig.ClampOpacity(ReadInt(map, "WindowOpacity", 100));
                config.EndfieldUnlocked = ReadBool(map, "EndfieldUnlocked", false);
                if (string.Equals(config.UiStyle, "endfield", StringComparison.OrdinalIgnoreCase) && !config.EndfieldUnlocked)
                    config.UiStyle = "classic";

                string ex;
                if (map.TryGetValue("Exclusions", out ex) && !string.IsNullOrEmpty(ex))
                {
                    string[] parts = ex.Split('|');
                    for (int i = 0; i < parts.Length; i++)
                    {
                        string n = ProcessPolicy.NormalizeExclusion(parts[i]);
                        if (n.Length > 0 && !config.HasExclusion(n)) config.Exclusions.Add(n);
                    }
                }

                config.LastCleanTerminated = (int)Math.Max(0, ReadLong(map, "LastCleanTerminated", 0));
                long ticks = ReadLong(map, "LastCleanUtcTicks", 0);
                if (ticks > 0 && ticks <= DateTime.MaxValue.Ticks)
                {
                    config.HasLastClean = true;
                    config.LastCleanUtc = new DateTime(ticks, DateTimeKind.Utc);
                    config.LastCleanFreedBytes = Math.Max(0, ReadLong(map, "LastCleanFreedBytes", 0));
                    config.LastCleanProcessed = (int)Math.Max(0, ReadLong(map, "LastCleanProcessed", 0));
                    config.LastCleanSkipped = (int)Math.Max(0, ReadLong(map, "LastCleanSkipped", 0));
                    config.LastCleanDeep = ReadBool(map, "LastCleanDeep", false);
                }
            }
            catch
            {
                return AppConfig.CreateDefault();
            }
            return config;
        }

        private static bool ReadBool(Dictionary<string, string> map, string key, bool fallback)
        {
            string value;
            if (!map.TryGetValue(key, out value) || value == null) return fallback;
            bool b;
            if (bool.TryParse(value, out b)) return b;
            if (value == "1") return true;
            if (value == "0") return false;
            return fallback;
        }

        private static int ReadInt(Dictionary<string, string> map, string key, int fallback)
        {
            string value;
            int n;
            if (map.TryGetValue(key, out value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                return n;
            return fallback;
        }

        private static long ReadLong(Dictionary<string, string> map, string key, long fallback)
        {
            string value;
            long n;
            if (map.TryGetValue(key, out value) && long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                return n;
            return fallback;
        }

        public static bool Save(AppConfig config)
        {
            return SaveTo(ConfigPath, config);
        }

        public static bool SaveTo(string path, AppConfig config)
        {
            if (config == null) return false;
            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# LI清 settings");
                sb.AppendLine("AutoClean=" + (config.AutoClean ? "true" : "false"));
                sb.AppendLine("IntervalMinutes=" + config.IntervalMinutes.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("DeepClean=" + (config.DeepClean ? "true" : "false"));
                sb.AppendLine("DeepPrerequisites=" + (config.DeepPrerequisites ? "true" : "false"));
                sb.AppendLine("MinimizeToTray=" + (config.MinimizeToTray ? "true" : "false"));
                sb.AppendLine("NotifyOnClean=" + (config.NotifyOnClean ? "true" : "false"));
                sb.AppendLine("KillNonExcluded=" + (config.KillNonExcluded ? "true" : "false"));
                sb.AppendLine("Language=" + Loc.NormalizeLanguage(config.Language));
                sb.AppendLine("AutoUpdateCheck=" + (config.AutoUpdateCheck ? "true" : "false"));
                sb.AppendLine("NoticeAccepted=" + (config.NoticeAccepted ? "true" : "false"));
                sb.AppendLine("ThemePreset=" + ThemeManager.NormalizePreset(config.ThemePreset));
                sb.AppendLine("AccentColor=" + ThemeManager.NormalizeAccent(config.AccentColor));
                sb.AppendLine("BackgroundImage=" + (config.BackgroundImage ?? "").Replace("\r", "").Replace("\n", ""));
                sb.AppendLine("UiStyle=" + ThemeManager.NormalizeStyle(config.UiStyle));
                sb.AppendLine("AppearanceMode=" + ThemeManager.NormalizeAppearance(config.AppearanceMode));
                sb.AppendLine("WindowOpacity=" + AppConfig.ClampOpacity(config.WindowOpacity).ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("EndfieldUnlocked=" + (config.EndfieldUnlocked ? "true" : "false"));
                sb.AppendLine("Exclusions=" + string.Join("|", config.Exclusions.ToArray()));
                sb.AppendLine("LastCleanUtcTicks=" + (config.HasLastClean ? config.LastCleanUtc.Ticks : 0).ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("LastCleanFreedBytes=" + config.LastCleanFreedBytes.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("LastCleanProcessed=" + config.LastCleanProcessed.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("LastCleanSkipped=" + config.LastCleanSkipped.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("LastCleanTerminated=" + config.LastCleanTerminated.ToString(CultureInfo.InvariantCulture));
                sb.AppendLine("LastCleanDeep=" + (config.LastCleanDeep ? "true" : "false"));

                string temp = path + ".tmp";
                File.WriteAllText(temp, sb.ToString(), new UTF8Encoding(false));
                if (File.Exists(path))
                {
                    try
                    {
                        File.Replace(temp, path, null);
                        return true;
                    }
                    catch
                    {
                        File.Copy(temp, path, true);
                        File.Delete(temp);
                        return true;
                    }
                }
                File.Move(temp, path);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Opens the data folder in Explorer. Uses ShellExecute on the folder first,
        /// then the explicitly located explorer.exe as a fallback so a broken PATH or
        /// registry association does not turn the button into a silent failure.
        /// </summary>
        public static bool TryOpenConfigFolder(out string error)
        {
            error = "";
            string dir = ConfigDirectory;
            try { Directory.CreateDirectory(dir); }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }

            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = dir;
                psi.UseShellExecute = true;
                Process.Start(psi);
                return true;
            }
            catch { }

            try
            {
                string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                string explorer = windows.Length > 0 ? Path.Combine(windows, "explorer.exe") : "explorer.exe";
                if (!File.Exists(explorer)) explorer = "explorer.exe";
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = explorer;
                psi.Arguments = "\"" + dir + "\"";
                psi.UseShellExecute = false;
                Process.Start(psi);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }

    internal static class StartupManager
    {
        private const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string ValueName = "LIClear";
        private const string LegacyValueName = "QingFengMem";
        private const string TaskName = "LIClearDeepClean";

        private static string ExecutablePath
        {
            get { return System.Windows.Forms.Application.ExecutablePath; }
        }

        private static string NormalCommand
        {
            get { return "\"" + ExecutablePath + "\" --minimized"; }
        }

        private static string SchtasksPath
        {
            get
            {
                try
                {
                    string system = Environment.GetFolderPath(Environment.SpecialFolder.System);
                    if (system.Length > 0)
                    {
                        string candidate = Path.Combine(system, "schtasks.exe");
                        if (File.Exists(candidate)) return candidate;
                    }
                }
                catch { }
                return "schtasks.exe";
            }
        }

        public static bool IsRunKeyEnabled()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    if (key == null) return false;
                    object value = key.GetValue(ValueName);
                    return value is string && ((string)value).Length > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool IsElevatedTaskEnabled()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(SchtasksPath, "/Query /TN \"" + TaskName + "\"");
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return false;
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    if (!p.WaitForExit(4000))
                    {
                        try { p.Kill(); } catch { }
                        return false;
                    }
                    return p.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool IsEnabled()
        {
            return IsRunKeyEnabled() || IsElevatedTaskEnabled();
        }

        private static bool RunSchtasks(string arguments)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(SchtasksPath, arguments);
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) return false;
                    p.BeginOutputReadLine();
                    p.BeginErrorReadLine();
                    if (!p.WaitForExit(8000))
                    {
                        try { p.Kill(); } catch { }
                        return false;
                    }
                    return p.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private static void WriteRunValue()
        {
            using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (key == null) throw new InvalidOperationException("注册表启动项写入失败");
                key.SetValue(ValueName, NormalCommand, Microsoft.Win32.RegistryValueKind.String);
                try { key.DeleteValue(LegacyValueName, false); } catch { }
            }
        }

        private static void DeleteRunValues()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    try { key.DeleteValue(ValueName, false); } catch { }
                    try { key.DeleteValue(LegacyValueName, false); } catch { }
                }
            }
            catch { }
        }

        private static bool CreateElevatedTask()
        {
            string exe = ExecutablePath;
            string taskCommand = "\\\"" + exe + "\\\" --minimized --elevated";
            string args = "/Create /TN \"" + TaskName + "\" /TR \"" + taskCommand + "\" /SC ONLOGON /RL HIGHEST /F";
            return RunSchtasks(args);
        }

        private static bool DeleteElevatedTaskIfExists()
        {
            if (!IsElevatedTaskEnabled()) return true;
            return RunSchtasks("/Delete /TN \"" + TaskName + "\" /F");
        }

        /// <summary>
        /// Enables or disables autostart. When preferElevated is true a logon task with
        /// highest privileges is tried first, then the normal Run key is used as fallback.
        /// usingElevatedTask tells the caller whether the elevated task is active.
        /// </summary>
        public static bool SetEnabled(bool enabled, bool preferElevated, out bool usingElevatedTask)
        {
            usingElevatedTask = false;
            if (enabled)
            {
                if (preferElevated && CreateElevatedTask())
                {
                    DeleteRunValues();
                    usingElevatedTask = true;
                    return true;
                }

                DeleteElevatedTaskIfExists();
                try
                {
                    WriteRunValue();
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            DeleteRunValues();
            bool taskGone = DeleteElevatedTaskIfExists();
            return taskGone;
        }

        /// <summary>If autostart is on but the exe moved, refresh the stored Run command.</summary>
        public static void RefreshPathIfEnabled()
        {
            try
            {
                using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey, true))
                {
                    if (key == null) return;
                    string existing = key.GetValue(ValueName) as string;
                    string legacy = key.GetValue(LegacyValueName) as string;
                    if ((existing == null || existing.Length == 0) && legacy != null && legacy.Length > 0)
                    {
                        key.SetValue(ValueName, NormalCommand, Microsoft.Win32.RegistryValueKind.String);
                        existing = NormalCommand;
                    }
                    if (existing != null && existing.Length > 0 && !string.Equals(existing, NormalCommand, StringComparison.OrdinalIgnoreCase))
                        key.SetValue(ValueName, NormalCommand, Microsoft.Win32.RegistryValueKind.String);
                    if (legacy != null)
                    {
                        try { key.DeleteValue(LegacyValueName, false); } catch { }
                    }
                }
            }
            catch { }
        }
    }

    internal static class FormatUtil
    {
        public static string FormatBytes(long bytes)
        {
            if (bytes <= 0) return "0 MB";
            double gb = bytes / 1073741824.0;
            if (gb >= 1.0) return gb.ToString("0.##", CultureInfo.InvariantCulture) + " GB";
            double mb = bytes / 1048576.0;
            if (mb >= 100.0) return mb.ToString("0", CultureInfo.InvariantCulture) + " MB";
            if (mb >= 1.0) return mb.ToString("0.#", CultureInfo.InvariantCulture) + " MB";
            double kb = bytes / 1024.0;
            if (kb >= 1.0) return kb.ToString("0", CultureInfo.InvariantCulture) + " KB";
            return bytes.ToString(CultureInfo.InvariantCulture) + " B";
        }

        public static string FormatGaugeGb(ulong bytes)
        {
            return (bytes / 1073741824.0).ToString("0.0", CultureInfo.InvariantCulture) + " GB";
        }

        public static string FormatClock(DateTime local)
        {
            return local.ToString("HH:mm", CultureInfo.InvariantCulture);
        }

        public static string FormatWhen(DateTime utc)
        {
            return FormatWhenLocal(utc.ToLocalTime());
        }

        public static string FormatWhenLocal(DateTime local)
        {
            DateTime today = DateTime.Today;
            if (local.Date == today) return Loc.T("今天 ", "Today ") + local.ToString("HH:mm", CultureInfo.InvariantCulture);
            if (local.Date == today.AddDays(-1)) return Loc.T("昨天 ", "Yesterday ") + local.ToString("HH:mm", CultureInfo.InvariantCulture);
            if (local.Date == today.AddDays(1)) return Loc.T("明天 ", "Tomorrow ") + local.ToString("HH:mm", CultureInfo.InvariantCulture);
            return local.ToString("MM-dd HH:mm", CultureInfo.InvariantCulture);
        }
    }
}
