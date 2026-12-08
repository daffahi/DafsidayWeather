namespace DafsidayWeather.Web.Models
{
    public class CitySearchResult
    {
        public string Name { get; set; } = string.Empty;

        public string? Region { get; set; }

        public string Country { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}