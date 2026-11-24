using System;
using System.Globalization;
using System.Text;

namespace Maynabunk.Utils
{
    public static class CurrencyFormatter
    {
        private static readonly CultureInfo IdCulture = new CultureInfo("id-ID");
        private static readonly char[] CodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789".ToCharArray();

        public static string FormatRupiah(long amount)
        {
            long safe = Math.Max(0L, amount);
            return "Rp " + safe.ToString("N0", IdCulture);
        }

        public static string FormatPlusRupiah(long amount)
        {
            long safe = Math.Max(0L, amount);
            return "+Rp " + safe.ToString("N0", IdCulture);
        }

        public static string FormatDateId(DateTime utcDate)
        {
            DateTime local = utcDate.Kind == DateTimeKind.Utc ? utcDate.ToLocalTime() : utcDate;
            return local.ToString("dd MMM yyyy", IdCulture);
        }

        public static long ParseRupiah(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return 0L;

            var sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                if (char.IsDigit(raw[i]))
                    sb.Append(raw[i]);
            }

            if (sb.Length == 0)
                return 0L;

            return long.TryParse(sb.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long value)
                ? value
                : 0L;
        }

        public static string GenerateInviteCode(int length = 6)
        {
            var rng = new Random(Guid.NewGuid().GetHashCode());
            var chars = new char[length];
            for (int i = 0; i < length; i++)
                chars[i] = CodeChars[rng.Next(CodeChars.Length)];
            return new string(chars);
        }

        public static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "MB";

            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();

            return (char.ToUpperInvariant(parts[0][0]).ToString() + char.ToUpperInvariant(parts[1][0])).ToUpperInvariant();
        }
    }
}
