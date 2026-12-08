using DafsidayWeather.Api.DTOs;

namespace DafsidayWeather.Api.Services.Interfaces
{
    public interface IWeatherService
    {
        Task<List<CitySearchResultDto>> SearchCitiesAsync(string query);

        Task<WeatherForecastDto> GetForecastAsync(double latitude, double longitude);
    }
}
