namespace DafsidayWeather.Web.Services
{
    public class WeatherApiException : Exception
    {
        public WeatherApiException(string message) : base(message)
        {
        }
    }
}