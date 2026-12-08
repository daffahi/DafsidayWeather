using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using DafsidayWeather.Api.Configuration;
using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Exceptions;
using DafsidayWeather.Api.Models.OpenMeteo;
using DafsidayWeather.Api.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace DafsidayWeather.Api.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly OpenMeteoSettings _settings;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(
            HttpClient httpClient,
            IMemoryCache cache,
            IOptions<OpenMeteoSettings> options,
            ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _cache = cache;
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<List<CitySearchResultDto>> SearchCitiesAsync(string query)
        {
            var normalized = query.Trim();
            var cacheKey = $"geo:{normalized.ToLowerInvariant()}";

            if (_cache.TryGetValue(cacheKey, out List<CitySearchResultDto>? cached) && cached is not null)
            {
                return cached;
            }

            var url = $"{_settings.GeocodingBaseUrl.TrimEnd('/')}/v1/search" +
                      $"?name={Uri.EscapeDataString(normalized)}&count=5&language=en&format=json";

            var response = await GetAsync<OpenMeteoGeocodingResponse>(url);

            var results = (response.Results ?? new List<OpenMeteoGeocodingResult>())
                .Select(r => new CitySearchResultDto
                {
                    Name = r.Name,
                    Region = r.Admin1,
                    Country = r.Country ?? string.Empty,
                    Latitude = r.Latitude,
                    Longitude = r.Longitude
                })
                .ToList();

            SetCache(cacheKey, results, TimeSpan.FromMinutes(_settings.GeocodingCacheMinutes));

            return results;
        }

        public async Task<WeatherForecastDto> GetForecastAsync(double latitude, double longitude)
        {
            // Dibulatkan 2 desimal (sekitar 1 km): cache lebih sering terpakai,
            // dan jumlah kunci cache yang bisa dibuat orang luar jadi terbatas
            var lat = FormatCoordinate(latitude);
            var lon = FormatCoordinate(longitude);
            var cacheKey = $"forecast:{lat}:{lon}";

            if (_cache.TryGetValue(cacheKey, out WeatherForecastDto? cached) && cached is not null)
            {
                return cached;
            }

            var url = $"{_settings.ForecastBaseUrl.TrimEnd('/')}/v1/forecast" +
                      $"?latitude={lat}&longitude={lon}" +
                      "&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code,is_day" +
                      "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
                      "&timezone=auto&forecast_days=7";

            var response = await GetAsync<OpenMeteoForecastResponse>(url);
            var forecast = MapToDto(response);

            SetCache(cacheKey, forecast, TimeSpan.FromMinutes(_settings.ForecastCacheMinutes));

            return forecast;
        }

        private async Task<T> GetAsync<T>(string url)
        {
            try
            {
                using var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Open-Meteo returned status {StatusCode}", (int)response.StatusCode);
                    throw new ExternalServiceException("Weather provider is currently unavailable.");
                }

                var result = await response.Content.ReadFromJsonAsync<T>();

                return result ?? throw new ExternalServiceException("Weather provider returned an empty response.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Could not reach Open-Meteo");
                throw new ExternalServiceException("Weather provider is currently unavailable.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogWarning(ex, "Open-Meteo request timed out");
                throw new ExternalServiceException("Weather provider took too long to respond.");
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Open-Meteo returned an unreadable response");
                throw new ExternalServiceException("Weather provider returned an invalid response.");
            }
        }

        private static WeatherForecastDto MapToDto(OpenMeteoForecastResponse response)
        {
            if (response.Current is null || response.Daily is null)
            {
                throw new ExternalServiceException("Weather provider returned incomplete data.");
            }

            var current = response.Current;
            var daily = response.Daily;

            var count = daily.Time.Count;
            var listsMatch = daily.WeatherCode.Count == count
                && daily.TemperatureMax.Count == count
                && daily.TemperatureMin.Count == count
                && daily.RainChanceMax.Count == count;

            if (!listsMatch)
            {
                throw new ExternalServiceException("Weather provider returned inconsistent data.");
            }

            var days = new List<DailyForecastDto>();

            for (var i = 0; i < count; i++)
            {
                days.Add(new DailyForecastDto
                {
                    Date = DateOnly.ParseExact(daily.Time[i], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    MinTemperatureC = daily.TemperatureMin[i],
                    MaxTemperatureC = daily.TemperatureMax[i],
                    RainChancePercent = daily.RainChanceMax[i] ?? 0,
                    Condition = WeatherCodeDescriber.Describe(daily.WeatherCode[i])
                });
            }

            return new WeatherForecastDto
            {
                Latitude = response.Latitude,
                Longitude = response.Longitude,
                Timezone = response.Timezone,
                Current = new CurrentWeatherDto
                {
                    ObservedAt = current.Time,
                    TemperatureC = current.Temperature,
                    FeelsLikeC = current.ApparentTemperature,
                    HumidityPercent = current.Humidity,
                    WindSpeedKmh = current.WindSpeed,
                    Condition = WeatherCodeDescriber.Describe(current.WeatherCode),
                    IsDay = current.IsDay == 1
                },
                Daily = days
            };
        }

        private void SetCache<T>(string key, T value, TimeSpan duration)
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = duration,
                Size = 1
            };

            _cache.Set(key, value, options);
        }

        // InvariantCulture wajib: di locale Indonesia desimalnya koma, dan itu merusak URL
        private static string FormatCoordinate(double value)
        {
            return Math.Round(value, 2).ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
