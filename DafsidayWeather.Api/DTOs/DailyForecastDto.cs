namespace DafsidayWeather.Api.DTOs
{
    public class DailyForecastDto
    {
        public DateOnly Date { get; set; }

        public double MinTemperatureC { get; set; }

        public double MaxTemperatureC { get; set; }

        public int RainChancePercent { get; set; }

        public string Condition { get; set; } = string.Empty;
    }
}
