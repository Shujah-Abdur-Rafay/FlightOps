using System;
using System.Collections.Generic;

namespace FlightOps.Models
{
    public partial class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = null!;
        public int? AircraftId { get; set; }

        public string? DepartureAirport { get; set; }
        public string? ArrivalAirport { get; set; }

        public DateTime? ScheduledDeparture { get; set; }
        public DateTime? ScheduledArrival { get; set; }
        public DateTime? ActualDeparture { get; set; }
        public DateTime? ActualArrival { get; set; }

        public string? Status { get; set; }
        public int? DelayMinutes { get; set; }

        // ✅ NEW (for OPS delay reasons)
        public string? DelayReason { get; set; }

        public string? Remarks { get; set; }

        public virtual Aircraft? Aircraft { get; set; }
        public virtual ICollection<Disruption> Disruptions { get; set; } = new List<Disruption>();
    }
}