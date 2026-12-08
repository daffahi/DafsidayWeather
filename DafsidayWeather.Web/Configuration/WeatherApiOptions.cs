namespace DafsidayWeather.Web.Configuration
{
    public class WeatherApiOptions
    {
        public const string SectionName = "WeatherApi";

        public string BaseUrl { get; set; } = string.Empty;

        public int TimeoutSeconds { get; set; } = 10;
    }
}