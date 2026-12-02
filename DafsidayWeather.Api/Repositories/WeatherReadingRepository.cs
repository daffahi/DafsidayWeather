using DafsidayWeather.Api.Data;
using DafsidayWeather.Api.Models;
using DafsidayWeather.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DafsidayWeather.Api.Repositories.Interfaces
{
    public class WeatherReadingRepository : IWeatherReadingRepository
    {
        private readonly AppDbContext _context;

        public WeatherReadingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<WeatherReading>> GetByLocationIdAsync(Guid locationId, int take)
        {
            return await _context.WeatherReadings
                .AsNoTracking()
                .Where(w => w.LocationId == locationId)
                .OrderByDescending(w => w.ObservedAt)
                .Take(take)
                .ToListAsync();
        }

        public async Task<WeatherReading?> GetLatestByLocationIdAsync(Guid locationId)
        {
            return await _context.WeatherReadings
                .AsNoTracking()
                .Where(w => w.LocationId == locationId)
                .OrderByDescending(w => w.ObservedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<WeatherReading?> GetByIdAsync(Guid id)
        {
            return await _context.WeatherReadings.FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<WeatherReading> AddAsync(WeatherReading reading)
        {
            _context.WeatherReadings.Add(reading);
            await _context.SaveChangesAsync();
            return reading;
        }
    }
}