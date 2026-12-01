using System.ComponentModel.DataAnnotations;

namespace DafsidayWeather.Api.DTOs;

public class CreateWeatherReadingDto
{
    [Required]
    public Guid LocationId { get; set; }

    [Required]
    public DateTime ObservedAt { get; set; }

    [Range(-90, 60)]
    public double TemperatureC { get; set; }

    [Range(0, 100)]
    public int HumidityPercent { get; set; }

    [Range(0, 500)]
    public double WindSpeedKmh { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Condition { get; set; } = string.Empty;
}