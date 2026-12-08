namespace DafsidayWeather.Api.DTOs
{
    public class WeatherForecastDto
    {
        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string Timezone { get; set; } = string.Empty;

        public CurrentWeatherDto Current { get; set; } = new();

        public List<DailyForecastDto> Daily { get; set; } = new();
    }
}
