using System;

namespace FlightOps.Models
{
    public class FlightTelemetry
    {
        public int Id { get; set; }

        // Link to your Flight entity
        public int FlightId { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Altitude { get; set; }    // feet
        public int Speed { get; set; }       // knots

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public virtual Flight? Flight { get; set; }
    }
}
