using DafsidayWeather.Api.Models;

namespace DafsidayWeather.Api.Repositories.Interfaces
{
    public interface IWeatherReadingRepository
    {
        Task<List<WeatherReading>> GetByLocationIdAsync(Guid locationId, int take);

        Task<WeatherReading?> GetLatestByLocationIdAsync(Guid locationId);

        Task<WeatherReading> AddAsync(WeatherReading reading);
    }
}