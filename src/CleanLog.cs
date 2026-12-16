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
                string mode = automatic ? "自动" : "手动";
                string deep = result.DeepCleanRequested
                    ? (result.DeepCleanSucceeded ? "深度" : "深度未生效(" + result.DeepCleanMessage + ")")
                    : "标准";
                StringBuilder sb = new StringBuilder();
                sb.Append(result.TimestampUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                sb.Append(" [").Append(mode).Append("/").Append(deep).Append("] ");
                sb.Append("清理=").Append(result.Processed.ToString(CultureInfo.InvariantCulture));
                sb.Append(" 结束=").Append(result.Terminated.ToString(CultureInfo.InvariantCulture));
                if (result.TerminateFailed > 0)
                    sb.Append(" 结束失败=").Append(result.TerminateFailed.ToString(CultureInfo.InvariantCulture));
                sb.Append(" 结束模式=").Append(result.KillRequested ? "开" : "关");
                sb.Append(" 跳过活跃=").Append(result.ActiveSkipped.ToString(CultureInfo.InvariantCulture));
                sb.Append(" 跳过保护=").Append(result.ProtectedSkipped.ToString(CultureInfo.InvariantCulture));
                sb.Append(" 跳过排除=").Append(result.ExcludedSkipped.ToString(CultureInfo.InvariantCulture));
                sb.Append(" 失败=").Append(result.Failed.ToString(CultureInfo.InvariantCulture));
                sb.Append(" 释放=").Append(FormatUtil.FormatBytes(result.FreedBytes));
                sb.Append(" 耗时=").Append(result.DurationMs.ToString("0", CultureInfo.InvariantCulture)).Append("ms");
                if (result.DeepCleanRequested && !result.DeepCleanSucceeded)
                    sb.Append(" 说明=").Append(result.DeepCleanMessage);
                sb.AppendLine();
                File.AppendAllText(path, sb.ToString(), new UTF8Encoding(false));
            }
            catch { }
        }
    }
}
