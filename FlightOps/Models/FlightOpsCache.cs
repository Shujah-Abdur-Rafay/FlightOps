using System;
using System.Collections.Generic;

namespace FlightOps.Models
{
    public class FlightOpsCache
    {
        public DashboardSummary LatestSummary { get; private set; } =
            new DashboardSummary(0, 0, 0, 0, new(), new());

        public DateTime LastUpdatedUtc { get; private set; }

        public void Update(DashboardSummary summary)
        {
            LatestSummary = summary;
            LastUpdatedUtc = DateTime.UtcNow;
        }
    }

    public record DashboardSummary(
        int TotalFlights,
        int DelayedFlights,
        int ActiveAircraft,
        double OnTimePerformance,
        Dictionary<string, int> DisruptionsByType,
        Dictionary<string, int> FlightsByRoute
    );
}
