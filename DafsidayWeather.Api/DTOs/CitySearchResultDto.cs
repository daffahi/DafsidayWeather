namespace DafsidayWeather.Api.DTOs
{
    public class CitySearchResultDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Region { get; set; }

        public string Country { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}
