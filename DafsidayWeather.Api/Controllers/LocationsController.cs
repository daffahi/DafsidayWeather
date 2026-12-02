using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DafsidayWeather.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocationDto>>> GetAll()
        {
            var locations = await _locationService.GetAllAsync();
            return Ok(locations);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<LocationDto>> GetById(Guid id)
        {
            var location = await _locationService.GetByIdAsync(id);
            return Ok(location);
        }

        [HttpPost]
        public async Task<ActionResult<LocationDto>> Create([FromBody] CreateLocationDto dto)
        {
            var location = await _locationService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = location.Id }, location);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<LocationDto>> Update(Guid id, [FromBody] UpdateLocationDto dto)
        {
            var location = await _locationService.UpdateAsync(id, dto);
            return Ok(location);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _locationService.DeleteAsync(id);
            return NoContent();
        }
    }
}