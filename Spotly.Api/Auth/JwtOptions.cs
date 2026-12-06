namespace Spotly.Auth
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "Spotly.Api";
        public string Audience { get; set; } = "Spotly.Mvc";

        public string Key { get; set; } = string.Empty;

        public int ExpiryMinutes { get; set; } = 60;
    }
}
