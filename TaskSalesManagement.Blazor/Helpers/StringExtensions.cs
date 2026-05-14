// Helpers/StringExtensions.cs
// String helper extensions used across Blazor components.

using System.Globalization;

namespace TaskSalesManagement.Blazor.Helpers
{
    public static class StringExtensions
    {
        // Converts "task-management" to "Task Management"
        public static string ToTitleCase(this string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            return CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(input.ToLower().Replace("-", " "));
        }

        // Truncates long strings with ellipsis
        public static string Truncate(this string input, int maxLength = 50)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input.Length <= maxLength
                ? input
                : $"{input[..maxLength]}...";
        }

        // Format currency value
        public static string ToCurrency(this decimal value, string symbol = "")
        {
            return $"{symbol}{value:N2}";
        }

        // Short date format: "15 Jan 2024"
        public static string ToShortDate(this DateTime date)
            => date.ToString("dd MMM yyyy");

        // Relative time: "2 hours ago", "3 days ago"
        public static string ToRelativeTime(this DateTime date)
        {
            var diff = DateTime.UtcNow - date.ToUniversalTime();

            return diff.TotalSeconds switch
            {
                < 60 => "Just now",
                < 3600 => $"{(int)diff.TotalMinutes}m ago",
                < 86400 => $"{(int)diff.TotalHours}h ago",
                < 604800 => $"{(int)diff.TotalDays}d ago",
                _ => date.ToString("dd MMM yyyy")
            };
        }
    }
}