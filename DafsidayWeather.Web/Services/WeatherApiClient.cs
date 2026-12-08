using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DafsidayWeather.Web.Models;
using DafsidayWeather.Web.Services.Interfaces;

namespace DafsidayWeather.Web.Services
{
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherApiClient> _logger;

        public WeatherApiClient(HttpClient httpClient, ILogger<WeatherApiClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<List<CitySearchResult>> SearchCitiesAsync(string query)
        {
            var url = $"api/weather/search?query={Uri.EscapeDataString(query.Trim())}";

            var result = await GetAsync<List<CitySearchResult>>(url);

            return result ?? new List<CitySearchResult>();
        }

        public async Task<WeatherForecast> GetForecastAsync(double latitude, double longitude)
        {
            // InvariantCulture wajib: di locale Indonesia desimalnya koma, dan itu merusak URL
            var lat = latitude.ToString("F2", CultureInfo.InvariantCulture);
            var lon = longitude.ToString("F2", CultureInfo.InvariantCulture);

            var url = $"api/weather/forecast?latitude={lat}&longitude={lon}";

            var result = await GetAsync<WeatherForecast>(url);

            return result ?? throw new WeatherApiException("Weather data is not available right now.");
        }

        private async Task<T?> GetAsync<T>(string url)
        {
            try
            {
                using var response = await _httpClient.GetAsync(url);

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    throw new WeatherApiException("Too many requests. Please try again in a moment.");
                }

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    throw new WeatherApiException("The request was not valid.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Weather API returned status {StatusCode}", (int)response.StatusCode);
                    throw new WeatherApiException("Weather service is currently unavailable.");
                }

                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Could not reach the weather API");
                throw new WeatherApiException("Weather service is currently unavailable.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogWarning(ex, "Weather API request timed out");
                throw new WeatherApiException("Weather service took too long to respond.");
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Weather API returned an unreadable response");
                throw new WeatherApiException("Weather service returned an invalid response.");
            }
        }
    }
}