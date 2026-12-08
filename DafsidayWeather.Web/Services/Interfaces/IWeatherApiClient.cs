using DafsidayWeather.Web.Models;

namespace DafsidayWeather.Web.Services.Interfaces
{
    public interface IWeatherApiClient
    {
        Task<List<CitySearchResult>> SearchCitiesAsync(string query);

        Task<WeatherForecast> GetForecastAsync(double latitude, double longitude);
    }
}