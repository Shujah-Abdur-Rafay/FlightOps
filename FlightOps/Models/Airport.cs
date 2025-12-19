namespace FlightOps.Models
{
    public class Airport
    {
        // Primary Key (as defined in DbContext)
        public string AirportCode { get; set; } = string.Empty;

        // Airport name (e.g. "Bahrain International Airport")
        public string Name { get; set; } = string.Empty;

        // City where the airport is located
        public string City { get; set; } = string.Empty;

        // Country name
        public string Country { get; set; } = string.Empty;

        // Time zone identifier (e.g. "Asia/Bahrain")
        public string TimeZone { get; set; } = string.Empty;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

    }
}
