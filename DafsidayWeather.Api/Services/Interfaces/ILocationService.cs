using DafsidayWeather.Api.DTOs;

namespace DafsidayWeather.Api.Services.Interfaces
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetAllAsync();

        Task<LocationDto> GetByIdAsync(Guid id);

        Task<LocationDto> CreateAsync(CreateLocationDto dto);

        Task<LocationDto> UpdateAsync(Guid id, UpdateLocationDto dto);

        Task DeleteAsync(Guid id);
    }
}