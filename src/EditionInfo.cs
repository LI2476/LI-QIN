using System;

namespace QingFengMem
{
    /// <summary>Build-time edition and release-endpoint configuration.</summary>
    internal static class EditionInfo
    {
#if EDITION_FULL
        public const bool IsFull = true;
#else
        public const bool IsFull = false;
#endif
        public const string Version = "2.4.0";
        // Contract: the Full Edition exe is exactly 325 KB (332,800 bytes).
        public const int FullExeBytes = 325 * 1024;
        public const string GitHubUser = "LI2476";

        // Release endpoints are filled at deployment time (or overridden with the
        // LIQING_REPO / LIQING_UPDATE_FEED / LIQING_STATS_URL environment variables).
        public const string RepoName = "LI-QING";
        public const string UpdateFeedUrl = "";
        public const string DownloadStatsUrl = "";

        public static string EffectiveRepoName
        {
            get
            {
                string v = Environment.GetEnvironmentVariable("LIQING_REPO");
                return !string.IsNullOrEmpty(v) ? v.Trim() : RepoName;
            }
        }

        public static string EffectiveUpdateFeed
        {
            get
            {
                string v = Environment.GetEnvironmentVariable("LIQING_UPDATE_FEED");
                return !string.IsNullOrEmpty(v) ? v.Trim() : UpdateFeedUrl;
            }
        }

        public static string EffectiveStatsUrl
        {
            get
            {
                string v = Environment.GetEnvironmentVariable("LIQING_STATS_URL");
                return !string.IsNullOrEmpty(v) ? v.Trim() : DownloadStatsUrl;
            }
        }

        public static string RepoUrl
        {
            get
            {
                string repo = EffectiveRepoName;
                return repo.Length > 0
                    ? "https://github.com/" + GitHubUser + "/" + repo
                    : "https://github.com/" + GitHubUser;
            }
        }
    }
}
