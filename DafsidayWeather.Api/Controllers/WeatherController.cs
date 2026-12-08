using System.ComponentModel.DataAnnotations;
using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DafsidayWeather.Api.Controllers
{
    [ApiController]
    [Route("api/weather")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<CitySearchResultDto>>> Search(
            [FromQuery, Required, StringLength(100, MinimumLength = 2)] string query)
        {
            var cities = await _weatherService.SearchCitiesAsync(query);
            return Ok(cities);
        }

        [HttpGet("forecast")]
        public async Task<ActionResult<WeatherForecastDto>> GetForecast(
            [FromQuery, Required, Range(-90, 90)] double? latitude,
            [FromQuery, Required, Range(-180, 180)] double? longitude)
        {
            var forecast = await _weatherService.GetForecastAsync(latitude!.Value, longitude!.Value);
            return Ok(forecast);
        }
    }
}
