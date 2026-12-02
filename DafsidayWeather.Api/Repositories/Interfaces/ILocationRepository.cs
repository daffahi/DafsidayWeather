using DafsidayWeather.Api.Models;

namespace DafsidayWeather.Api.Repositories.Interfaces
{
    public interface ILocationRepository
    {
        Task<List<Location>> GetAllAsync();

        Task<Location?> GetByIdAsync(Guid id);

        Task<bool> ExistsAsync(string name, string country);

        Task<Location> AddAsync(Location location);

        Task UpdateAsync(Location location);

        Task DeleteAsync(Location location);
    }
}