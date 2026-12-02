using DafsidayWeather.Api.DTOs;
using DafsidayWeather.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DafsidayWeather.Api.Controllers
{
    public class LocationsController
    {
        [ApiController]
        [Route("api/[controller]")]

        public class LocationController : ControllerBase
        {
            private readonly ILocationService _locationService;

            public LocationController(ILocationService locationService)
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
                var locations = await _locationService.GetByIdAsync(id);
                return Ok(locations);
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
            public async Task<ActionResult> Delete(Guid id)
            {
                await _locationService.DeleteAsync(id);
                return NoContent();
            }
        }
    }
}
