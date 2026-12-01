namespace DafsidayWeather.Api.Models
{
    public class Location : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public ICollection<WeatherReading> WeatherReadings { get; set; } = new List<WeatherReading>();
    }
}
