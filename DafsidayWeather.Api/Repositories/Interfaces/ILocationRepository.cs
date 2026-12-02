using DafsidayWeather.Api.Models;

namespace DafsidayWeather.Api.Interfaces
{
    public interface ILocationRepository
    {
        Task<List<Location>> GetAllAsync();

        Task<Location?> GetByIdAsync(Guid id);

        Task<bool> ExistsAsync(Guid id);

        Task<Location> AddAsync(Location location);

        Task UpdateAsync(Location location);

        Task DeleteAsync(Location location);
    }
}