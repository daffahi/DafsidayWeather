using DafsidayWeather.Api.DTOs;

namespace DafsidayWeather.Api.Services.Interfaces
{
    public interface IWeatherReadingService
    {
        Task<List<WeatherReadingDto>> GetByLocationAsync(Guid locationId, int take);

        Task<WeatherReadingDto> GetLatestAsync(Guid locationId);

        Task<WeatherReadingDto> CreateAsync(CreateWeatherReadingDto dto);
    }
}