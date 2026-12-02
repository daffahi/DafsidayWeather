using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Exceptions;
using DafsidayWeather.Api.Models;
using DafsidayWeather.Api.Repositories.Interfaces;
using DafsidayWeather.Api.Services.Interfaces;

namespace DafsidayWeather.Api.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<List<LocationDto>> GetAllAsync()
        {
            var locations = await _locationRepository.GetAllAsync();
            return locations.Select(MapToDto).ToList();
        }

        public async Task<LocationDto> GetByIdAsync(Guid id)
        {
            var location = await _locationRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Location not found.");

            return MapToDto(location);
        }

        public async Task<LocationDto> CreateAsync(CreateLocationDto dto)
        {
            var name = dto.Name.Trim();
            var country = dto.Country.Trim();

            if (await _locationRepository.ExistsAsync(name, country))
            {
                throw new ConflictException("Location already exists.");
            }

            var location = new Location
            {
                Name = name,
                Country = country,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude
            };

            await _locationRepository.AddAsync(location);

            return MapToDto(location);
        }

        public async Task<LocationDto> UpdateAsync(Guid id, UpdateLocationDto dto)
        {
            var location = await _locationRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Location not found.");

            var name = dto.Name.Trim();
            var country = dto.Country.Trim();

            var identityChanged = location.Name != name || location.Country != country;

            if (identityChanged && await _locationRepository.ExistsAsync(name, country))
            {
                throw new ConflictException("Location already exists.");
            }

            location.Name = name;
            location.Country = country;
            location.Latitude = dto.Latitude;
            location.Longitude = dto.Longitude;

            await _locationRepository.UpdateAsync(location);

            return MapToDto(location);
        }

        public async Task DeleteAsync(Guid id)
        {
            var location = await _locationRepository.GetByIdAsync(id)
                ?? throw new NotFoundException("Location not found.");

            await _locationRepository.DeleteAsync(location);
        }

        private static LocationDto MapToDto(Location location)
        {
            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Country = location.Country,
                Latitude = location.Latitude,
                Longitude = location.Longitude
            };
        }
    }
}