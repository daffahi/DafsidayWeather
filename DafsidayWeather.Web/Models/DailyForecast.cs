namespace DafsidayWeather.Web.Models
{
    public class DailyForecast
    {
        public DateOnly Date { get; set; }

        public double MinTemperatureC { get; set; }

        public double MaxTemperatureC { get; set; }

        public int RainChancePercent { get; set; }

        public string Condition { get; set; } = string.Empty;
    }
}