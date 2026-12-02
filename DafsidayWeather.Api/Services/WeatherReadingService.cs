using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Exceptions;
using DafsidayWeather.Api.Models;
using DafsidayWeather.Api.Repositories.Interfaces;
using DafsidayWeather.Api.Services.Interfaces;

namespace DafsidayWeather.Api.Services
{
    public class WeatherReadingService : IWeatherReadingService
    {
        private const int MinTake = 1;
        private const int MaxTake = 100;

        private readonly IWeatherReadingRepository _weatherReadingRepository;
        private readonly ILocationRepository _locationRepository;

        public WeatherReadingService(
            IWeatherReadingRepository weatherReadingRepository,
            ILocationRepository locationRepository)
        {
            _weatherReadingRepository = weatherReadingRepository;
            _locationRepository = locationRepository;
        }

        public async Task<List<WeatherReadingDto>> GetByLocationAsync(Guid locationId, int take)
        {
            await EnsureLocationExistsAsync(locationId);

            // Jumlah data dibatasi supaya satu request tidak menarik terlalu banyak baris
            var safeTake = Math.Clamp(take, MinTake, MaxTake);

            var readings = await _weatherReadingRepository.GetByLocationIdAsync(locationId, safeTake);
            return readings.Select(MapToDto).ToList();
        }

        public async Task<WeatherReadingDto> GetLatestAsync(Guid locationId)
        {
            await EnsureLocationExistsAsync(locationId);

            var reading = await _weatherReadingRepository.GetLatestByLocationIdAsync(locationId)
                ?? throw new NotFoundException("No weather reading found for this location.");

            return MapToDto(reading);
        }

        public async Task<WeatherReadingDto> CreateAsync(CreateWeatherReadingDto dto)
        {
            await EnsureLocationExistsAsync(dto.LocationId);

            var reading = new WeatherReading
            {
                LocationId = dto.LocationId,
                ObservedAt = dto.ObservedAt.ToUniversalTime(),
                TemperatureC = dto.TemperatureC,
                HumidityPercent = dto.HumidityPercent,
                WindSpeedKmh = dto.WindSpeedKmh,
                Condition = dto.Condition.Trim()
            };

            await _weatherReadingRepository.AddAsync(reading);

            return MapToDto(reading);
        }

        private async Task EnsureLocationExistsAsync(Guid locationId)
        {
            var location = await _locationRepository.GetByIdAsync(locationId);

            if (location is null)
            {
                throw new NotFoundException("Location not found.");
            }
        }

        private static WeatherReadingDto MapToDto(WeatherReading reading)
        {
            return new WeatherReadingDto
            {
                Id = reading.Id,
                LocationId = reading.LocationId,
                ObservedAt = reading.ObservedAt,
                TemperatureC = reading.TemperatureC,
                TemperatureF = reading.TemperatureF,
                HumidityPercent = reading.HumidityPercent,
                WindSpeedKmh = reading.WindSpeedKmh,
                Condition = reading.Condition
            };
        }
    }
}