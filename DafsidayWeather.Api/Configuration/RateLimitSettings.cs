namespace DafsidayWeather.Api.Configuration
{
    public class RateLimitSettings
    {
        public const string SectionName = "RateLimit";

        public int PermitLimit { get; set; } = 100;

        public int WindowSeconds { get; set; } = 60;
    }
}
