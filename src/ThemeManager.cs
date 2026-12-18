using System;
using System.Drawing;
using System.Text;
using Microsoft.Win32;

namespace QingFengMem
{
    internal static class ThemeManager
    {
        public static readonly string[] Presets = { "teal", "ocean", "violet", "sunset", "graphite" };
        public static readonly string[] Accents = { "#0EA47F", "#2563EB", "#7C3AED", "#E2580C", "#DB2777", "#0F766E" };
        public static readonly string[] Styles = { "classic", "liquid", "frosted", "minimal" };
        public static readonly string[] Appearances = { "auto", "light", "dark" };

        public static string NormalizePreset(string value)
        {
            string v = (value ?? "").Trim().ToLowerInvariant();
            for (int i = 0; i < Presets.Length; i++)
                if (string.Equals(Presets[i], v, StringComparison.Ordinal)) return Presets[i];
            return "teal";
        }

        public static readonly string HiddenStyle = "endfield";

        public static string NormalizeStyle(string value)
        {
            string v = (value ?? "").Trim().ToLowerInvariant();
            if (v == HiddenStyle) return HiddenStyle;
            for (int i = 0; i < Styles.Length; i++)
                if (string.Equals(Styles[i], v, StringComparison.Ordinal)) return Styles[i];
            return "classic";
        }

        public static string NormalizeAppearance(string value)
        {
            string v = (value ?? "").Trim().ToLowerInvariant();
            for (int i = 0; i < Appearances.Length; i++)
                if (string.Equals(Appearances[i], v, StringComparison.Ordinal)) return Appearances[i];
            return "auto";
        }

        public static string NormalizeAccent(string value)
        {
            Color c;
            if (!TryParseHex(value, out c)) return "";
            return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        public static bool TryParseHex(string value, out Color color)
        {
            color = Color.Empty;
            string v = (value ?? "").Trim();
            if (v.StartsWith("#")) v = v.Substring(1);
            if (v.Length != 6) return false;
            try
            {
                int rgb = int.Parse(v, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture);
                color = Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
                return true;
            }
            catch { return false; }
        }

        public static string PresetLabel(string preset, bool english)
        {
            switch (NormalizePreset(preset))
            {
                case "ocean": return english ? "Ocean" : "海蓝";
                case "violet": return english ? "Violet" : "紫罗兰";
                case "sunset": return english ? "Sunset" : "暖阳";
                case "graphite": return english ? "Graphite" : "石墨";
                default: return english ? "Jade" : "青玉";
            }
        }

        public static string StyleLabel(string style, bool english)
        {
            switch (NormalizeStyle(style))
            {
                case "liquid": return english ? "Liquid Glass" : "液态玻璃";
                case "frosted": return english ? "Frosted Glass" : "磨砂玻璃";
                case "minimal": return english ? "Minimal" : "极简";
                case "endfield": return english ? "Endfield" : "终末地";
                default: return english ? "Classic" : "经典";
            }
        }

        public static string AppearanceLabel(string mode, bool english)
        {
            switch (NormalizeAppearance(mode))
            {
                case "light": return english ? "Light" : "白天";
                case "dark": return english ? "Dark" : "夜晚";
                default: return english ? "Auto" : "跟随系统";
            }
        }

        public static bool ResolveDark(string mode)
        {
            mode = NormalizeAppearance(mode);
            if (mode == "dark") return true;
            if (mode == "light") return false;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", false))
                {
                    if (key != null)
                    {
                        object v = key.GetValue("AppsUseLightTheme");
                        if (v is int) return (int)v == 0;
                    }
                }
            }
            catch { }
            return false;
        }

        public static void Apply(string preset, string accentHex, bool hasBackground)
        {
            Apply(preset, accentHex, hasBackground, "classic", "auto");
        }

        public static void Apply(string preset, string accentHex, bool hasBackground, string uiStyle, string appearanceMode)
        {
            preset = NormalizePreset(preset);
            uiStyle = NormalizeStyle(uiStyle);
            appearanceMode = NormalizeAppearance(appearanceMode);
            bool dark = ResolveDark(appearanceMode);
            Color bg, top, bottom, accent;

            if (!dark)
            {
                switch (preset)
                {
                    case "ocean":
                        bg = Color.FromArgb(243, 247, 252); top = Color.FromArgb(10, 34, 60); bottom = Color.FromArgb(12, 58, 92);
                        accent = Color.FromArgb(37, 99, 235); break;
                    case "violet":
                        bg = Color.FromArgb(247, 244, 251); top = Color.FromArgb(34, 23, 58); bottom = Color.FromArgb(55, 35, 86);
                        accent = Color.FromArgb(124, 58, 237); break;
                    case "sunset":
                        bg = Color.FromArgb(250, 247, 244); top = Color.FromArgb(53, 31, 23); bottom = Color.FromArgb(84, 45, 28);
                        accent = Color.FromArgb(226, 88, 12); break;
                    case "graphite":
                        bg = Color.FromArgb(242, 244, 246); top = Color.FromArgb(24, 28, 33); bottom = Color.FromArgb(40, 46, 54);
                        accent = Color.FromArgb(71, 85, 105); break;
                    default:
                        bg = Color.FromArgb(244, 247, 249); top = Color.FromArgb(12, 47, 44); bottom = Color.FromArgb(9, 57, 51);
                        accent = Color.FromArgb(14, 164, 127); break;
                }
            }
            else
            {
                switch (preset)
                {
                    case "ocean":
                        bg = Color.FromArgb(15, 24, 38); top = Color.FromArgb(6, 16, 30); bottom = Color.FromArgb(10, 28, 48);
                        accent = Color.FromArgb(59, 130, 246); break;
                    case "violet":
                        bg = Color.FromArgb(22, 18, 34); top = Color.FromArgb(15, 11, 27); bottom = Color.FromArgb(34, 23, 56);
                        accent = Color.FromArgb(146, 112, 245); break;
                    case "sunset":
                        bg = Color.FromArgb(25, 20, 19); top = Color.FromArgb(20, 12, 10); bottom = Color.FromArgb(43, 24, 17);
                        accent = Color.FromArgb(236, 116, 44); break;
                    case "graphite":
                        bg = Color.FromArgb(18, 20, 24); top = Color.FromArgb(10, 12, 15); bottom = Color.FromArgb(26, 29, 35);
                        accent = Color.FromArgb(130, 148, 170); break;
                    default:
                        bg = Color.FromArgb(15, 23, 27); top = Color.FromArgb(6, 16, 18); bottom = Color.FromArgb(11, 31, 32);
                        accent = Color.FromArgb(24, 184, 146); break;
                }
            }

            Color custom;
            if (TryParseHex(accentHex, out custom))
            {
                accent = dark ? Color.FromArgb(
                    Math.Min(255, (int)Math.Round(custom.R * 0.88 + 30)),
                    Math.Min(255, (int)Math.Round(custom.G * 0.88 + 30)),
                    Math.Min(255, (int)Math.Round(custom.B * 0.88 + 30))) : custom;
            }

            UiTheme.SetPalette(bg, top, bottom, accent, hasBackground, uiStyle, dark);
        }
    }

}
