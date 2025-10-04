namespace CityInfoAPI.Models
{
    public class CityDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Population { get; set; }
        public string? Country { get; set; }
        public string? Region { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public DateTime EstablishedDate { get; set; }
        public bool IsCapital { get; set; }
        public string? TimeZone { get; set; }
        public string? OfficialLanguage { get; set; }
        public string? Currency { get; set; }
        public double? AreaKm2 { get; set; }
        public string? Mayor { get; set; }
        public string? Website { get; set; }
        public int TouristRating { get; set; } // 1-10 scale
    }
}














