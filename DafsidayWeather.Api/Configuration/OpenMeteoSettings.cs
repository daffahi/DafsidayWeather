namespace DafsidayWeather.Api.Configuration
{
    public class OpenMeteoSettings
    {
        public const string SectionName = "OpenMeteo";

        public string ForecastBaseUrl { get; set; } = "https://api.open-meteo.com";

        public string GeocodingBaseUrl { get; set; } = "https://geocoding-api.open-meteo.com";

        public int TimeoutSeconds { get; set; } = 5;

        public int ForecastCacheMinutes { get; set; } = 10;

        public int GeocodingCacheMinutes { get; set; } = 60;
    }
}