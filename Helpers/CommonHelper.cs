namespace VINTA_VIP_Module.Helpers
{
    public static class CommonHelper
    {
        /// <summary>
        /// Gets the current Philippine time (UTC+8).
        /// </summary>
        public static DateTime GetPhilippineTime()
        {
            var philippineTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, philippineTimeZone);
        }

        /// <summary>
        /// Formats a decimal value as Philippine Peso currency.
        /// </summary>
        public static string FormatCurrency(decimal amount)
        {
            return $"₱{amount:N2}";
        }

        /// <summary>
        /// Formats a DateTime to a standard display format.
        /// </summary>
        public static string FormatDateTime(DateTime? dateTime)
        {
            if (!dateTime.HasValue)
                return "N/A";
            return dateTime.Value.ToString("MMM dd, yyyy hh:mm tt");
        }

        /// <summary>
        /// Formats a DateTime to date only.
        /// </summary>
        public static string FormatDate(DateTime? dateTime)
        {
            if (!dateTime.HasValue)
                return "N/A";
            return dateTime.Value.ToString("MMM dd, yyyy");
        }

        /// <summary>
        /// Truncates a string to a specified length with ellipsis.
        /// </summary>
        public static string Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }

        /// <summary>
        /// Generates a unique reference number.
        /// </summary>
        public static string GenerateReferenceNumber()
        {
            return $"VINTA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }

        /// <summary>
        /// Returns a CSS class for status badge.
        /// </summary>
        public static string GetStatusBadgeClass(string? status)
        {
            return status?.ToLower() switch
            {
                "active" => "badge-status-active",
                "inactive" => "badge-status-inactive",
                _ => "badge-status-inactive"
            };
        }

        /// <summary>
        /// Calculates discount amount based on percentage.
        /// </summary>
        public static decimal CalculateDiscount(decimal amount, decimal discountPercentage)
        {
            if (discountPercentage < 0 || discountPercentage > 100)
                throw new ArgumentException("Discount percentage must be between 0 and 100.", nameof(discountPercentage));

            return amount * (discountPercentage / 100);
        }

        /// <summary>
        /// Converts points to currency value based on conversion rate.
        /// </summary>
        public static decimal ConvertPointsToCurrency(int points, decimal amount, int equivalentPoints)
        {
            if (equivalentPoints <= 0)
                throw new ArgumentException("Equivalent points must be greater than zero.", nameof(equivalentPoints));

            return (points / (decimal)equivalentPoints) * amount;
        }

        /// <summary>
        /// Gets initials from a full name.
        /// </summary>
        public static string GetInitials(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "?";

            var parts = fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0][0].ToString().ToUpper();

            return (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpper();
        }

        /// <summary>
        /// Validates if a username meets requirements (alphanumeric, 3-50 chars).
        /// </summary>
        public static bool IsValidUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return username.Length >= 3 && username.Length <= 50 &&
                   username.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '-');
        }
    }
}
