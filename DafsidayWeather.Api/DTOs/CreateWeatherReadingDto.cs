using System.ComponentModel.DataAnnotations;

namespace DafsidayWeather.Api.DTOs
{
    public class CreateWeatherReadingDto
    {
        [Required]
        public Guid LocationId { get; set; }

        [Range(-100, 100)]
        public double TemperatureCelcius { get; set; }

        [Range(0, 100)]
        public int Humidity { get; set; }

        [Range(0, 500)]
        public double WindSpeedKmh { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Condition { get; set; } = string.Empty;

        [Required]
        public DateTime RecordAt { get; set; }
    }
}
