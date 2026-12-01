namespace DafsidayWeather.Api.DTOs
{
    public class WeatherReadingDto
    {
        public Guid Id { get; set; }

        public Guid LocationId { get; set; }

        public DateTime ObservedAt { get; set; }

        public double TemperatureC { get; set; }

        public double TemperatureF { get; set; }

        public int HumidityPercent { get; set; }

        public double WindSpeedKmh { get; set; }

        public string Condition { get; set; } = string.Empty;
    }
}
