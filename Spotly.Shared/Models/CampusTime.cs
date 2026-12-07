namespace Spotly.Models
{
    public static class CampusTime
    {
        public const string ConfigKey = "Campus:TimeZone";
        public const string DefaultTimeZone = "America/Toronto";

        public static DateTime Now(string? timeZoneId = null) =>
            FromUtc(DateTime.UtcNow, timeZoneId);

        public static DateTime FromUtc(DateTime utc, string? timeZoneId = null)
        {
            var zone = TimeZoneInfo.FindSystemTimeZoneById(string.IsNullOrWhiteSpace(timeZoneId) ? DefaultTimeZone : timeZoneId);
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone);
        }
    }
}
