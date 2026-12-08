namespace DafsidayWeather.Web.Models
{
    public class WeatherForecast
    {
        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string Timezone { get; set; } = string.Empty;

        public CurrentWeather Current { get; set; } = new();

        public List<DailyForecast> Daily { get; set; } = new();
    }
}