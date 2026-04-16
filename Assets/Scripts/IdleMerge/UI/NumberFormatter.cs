namespace IdleMerge.UI
{
    public static class NumberFormatter
    {
        public const string FormatNormal = "normal";
        public const string FormatScientific = "scientific";

        private static string _format = FormatNormal;

        public static void SetFormat(string format)
        {
            _format = (format == FormatScientific) ? FormatScientific : FormatNormal;
        }

        public static string GetCurrentFormat() => _format;

        public static string Format(double value)
        {
            return _format == FormatScientific
                ? FormatSci(value)
                : FormatAbbr(value);
        }

        private static string FormatAbbr(double value)
        {
            if (value >= 1e15) return $"{value / 1e15:F2}Qa";
            if (value >= 1e12) return $"{value / 1e12:F2}T";
            if (value >= 1e9) return $"{value / 1e9:F2}B";
            if (value >= 1e6) return $"{value / 1e6:F2}M";
            if (value >= 1e3) return $"{value / 1e3:F2}K";
            return value == (int)value ? $"{value:F0}" : $"{value:F1}";
        }

        private static string FormatSci(double value)
        {
            return value == 0 ? "0" : $"{value:E2}";
        }
    }
}