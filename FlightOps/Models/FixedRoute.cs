using System;

namespace FlightOps.Models
{
    public class FixedRoute
    {
        public int Id { get; set; }

        public string FlightNumber { get; set; } = null!;
        public string Origin { get; set; } = null!;
        public string Destination { get; set; } = null!;

        // ✅ MUST be nullable to allow adding to existing table
        public TimeSpan? StdDepartureTime { get; set; }
        public TimeSpan? StdArrivalTime { get; set; }
    }
}
