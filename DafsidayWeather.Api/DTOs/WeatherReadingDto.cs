namespace DafsidayWeather.Api.DTOs
{
    public class WeatherReadingDto
    {
        public Guid Id { get; set; }

        public Guid LocationId { get; set; }

        public double TemperatureCelcius { get; set; }

        public int Humidity { get; set; }

        public double WindSpeedKmh { get; set; }

        public string Condition { get; set; } = string.Empty;

        public DateTime RecordAt { get; set; }
    }
}
