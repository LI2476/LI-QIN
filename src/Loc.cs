using System;
using System.Globalization;

namespace QingFengMem
{
    /// <summary>Small runtime language table; Chinese is the default, English is opt-in.</summary>
    internal static class Loc
    {
        private static bool english = false;

        public static bool IsEnglish
        {
            get { return english; }
        }

        public static string NormalizeLanguage(string code)
        {
            string s = (code ?? "").Trim().ToLowerInvariant();
            return s.StartsWith("en", StringComparison.Ordinal) ? "en" : "zh";
        }

        public static void SetLanguage(string code)
        {
            english = NormalizeLanguage(code) == "en";
        }

        public static string T(string zh, string en)
        {
            return english ? en : zh;
        }

        public static string F(string zhFormat, string enFormat, params object[] args)
        {
            return string.Format(CultureInfo.InvariantCulture, english ? enFormat : zhFormat, args);
        }
    }
}
