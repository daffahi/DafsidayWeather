namespace DafsidayWeather.Api.DTOs
{
    public class CurrentWeatherDto
    {
        public string ObservedAt { get; set; } = string.Empty;

        public double TemperatureC { get; set; }

        public double FeelsLikeC { get; set; }

        public int HumidityPercent { get; set; }

        public double WindSpeedKmh { get; set; }

        public string Condition { get; set; } = string.Empty;

        public bool IsDay { get; set; }
    }
}
