using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DafsidayWeather.Api.Controllers
{
    [ApiController]
    [Route("api/weather")]
    public class WeatherReadingsController : ControllerBase
    {
        private readonly IWeatherReadingService _weatherReadingService;

        public WeatherReadingsController(IWeatherReadingService weatherReadingService)
        {
            _weatherReadingService = weatherReadingService;
        }

        [HttpGet("{locationId:guid}")]
        public async Task<ActionResult<List<WeatherReadingDto>>> GetByLocation(Guid locationId, [FromQuery] int take = 10)
        {
            var readings = await _weatherReadingService.GetByLocationAsync(locationId, take);
            return Ok(readings);
        }

        [HttpGet("{locationId:guid}/latest")]
        public async Task<ActionResult<WeatherReadingDto>> GetLatest(Guid locationId)
        {
            var reading = await _weatherReadingService.GetLatestAsync(locationId);
            return Ok(reading);
        }

        [HttpPost]
        public async Task<ActionResult<WeatherReadingDto>> Create([FromBody] CreateWeatherReadingDto dto)
        {
            var reading = await _weatherReadingService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetLatest), new { locationId = reading.LocationId }, reading);
        }
    }
}