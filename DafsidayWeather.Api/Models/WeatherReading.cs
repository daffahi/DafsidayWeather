namespace DafsidayWeather.Api.Models
{
    public class WeatherReading : BaseEntity
    {
        public Guid LocationId { get; set; }

        public Location? Location { get; set; }

        public DateTime ObservedAt { get; set; }

        public double TemperatureC { get; set; }

        public double TemperatureF => 32 + (TemperatureC * 1.8);

        public int HumidityPercent { get; set; }

        public double WindSpeedKmh { get; set; }

        public string Condition { get; set; } = string.Empty;
    }
}
