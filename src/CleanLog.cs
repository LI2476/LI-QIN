using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace QingFengMem
{
    internal static class CleanLog
    {
        private const long MaxBytes = 256 * 1024;

        public static void Append(CleanResult result, bool automatic)
        {
            if (result == null) return;
            try
            {
                Directory.CreateDirectory(ConfigStore.ConfigDirectory);
                string path = ConfigStore.LogPath;
                if (File.Exists(path) && new FileInfo(path).Length > MaxBytes)
                {
                    string old = path + ".old";
                    if (File.Exists(old)) File.Delete(old);
                    File.Move(path, old);
                }
                string mode = automatic ? Loc.T("自动", "Auto") : Loc.T("手动", "Manual");
                string deep = result.DeepCleanRequested
                    ? (result.DeepCleanSucceeded ? Loc.T("深度", "Deep") : Loc.T("深度未生效(", "Deep inactive (") + result.DeepCleanMessage + ")")
                    : Loc.T("标准", "Standard");
                StringBuilder sb = new StringBuilder();
                sb.Append(result.TimestampUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                sb.Append(" [").Append(mode).Append("/").Append(deep).Append("] ");
                sb.Append(Loc.T("清理=", "Cleaned=")).Append(result.Processed.ToString(CultureInfo.InvariantCulture));
                sb.Append(Loc.T(" 结束=", " Terminated=")).Append(result.Terminated.ToString(CultureInfo.InvariantCulture));
                if (result.TerminateFailed > 0)
                    sb.Append(Loc.T(" 结束失败=", " TerminateFailed=")).Append(result.TerminateFailed.ToString(CultureInfo.InvariantCulture));
                sb.Append(Loc.T(" 结束模式=", " KillMode=")).Append(result.KillRequested ? Loc.T("开", "On") : Loc.T("关", "Off"));
                sb.Append(Loc.T(" 跳过活跃=", " SkipActive=")).Append(result.ActiveSkipped.ToString(CultureInfo.InvariantCulture));
                sb.Append(Loc.T(" 跳过保护=", " SkipProtected=")).Append(result.ProtectedSkipped.ToString(CultureInfo.InvariantCulture));
                sb.Append(Loc.T(" 跳过排除=", " SkipExcluded=")).Append(result.ExcludedSkipped.ToString(CultureInfo.InvariantCulture));
                sb.Append(Loc.T(" 失败=", " Failed=")).Append(result.Failed.ToString(CultureInfo.InvariantCulture));
                sb.Append(Loc.T(" 释放=", " Freed=")).Append(FormatUtil.FormatBytes(result.FreedBytes));
                sb.Append(Loc.T(" 耗时=", " Elapsed=")).Append(result.DurationMs.ToString("0", CultureInfo.InvariantCulture)).Append("ms");
                if (result.DeepCleanRequested && !result.DeepCleanSucceeded)
                    sb.Append(Loc.T(" 说明=", " Note=")).Append(result.DeepCleanMessage);
                sb.AppendLine();
                File.AppendAllText(path, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }
    }
}
