using FlightOps.Context;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly FlightOpsDbContext _context;
        public DashboardModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        public OverviewData? Overview { get; set; }
        public List<DisruptionGroup> DisruptionsByType { get; set; } = new();
        public List<RouteCount> RouteCounts { get; set; } = new();

        public async Task OnGetAsync()
        {
            Overview = new OverviewData
            {
                TotalFlights = await _context.Flights.CountAsync(),
                DelayedFlights = await _context.Flights.CountAsync(f => f.Status == "Delayed"),
                ActiveAircrafts = await _context.Aircrafts.CountAsync(a => a.Status == "Active"),
                TotalDisruptions = await _context.Disruptions.CountAsync(),
                OnTimePerformance = await CalculateOnTimePerformance()
            };

            // Group disruptions by type
            DisruptionsByType = await _context.Disruptions
                .GroupBy(d => d.Type)
                .Select(g => new DisruptionGroup { Type = g.Key, Count = g.Count() })
                .ToListAsync();

            // Group flights by route (Departure → Arrival)
            RouteCounts = await _context.Flights
                .GroupBy(f => f.DepartureAirport + " → " + f.ArrivalAirport)
                .Select(g => new RouteCount { Route = g.Key, Count = g.Count() })
                .OrderByDescending(r => r.Count)
                .Take(10)
                .ToListAsync();
        }

        private async Task<string> CalculateOnTimePerformance()
        {
            int total = await _context.Flights.CountAsync();
            int delayed = await _context.Flights.CountAsync(f => f.Status == "Delayed");
            int cancelled = await _context.Flights.CountAsync(f => f.Status == "Cancelled");

            if (total == 0) return "N/A";
            double onTime = ((double)(total - delayed - cancelled) / total) * 100;
            return $"{Math.Round(onTime, 2)}%";
        }

        // ======== Data Models ========

        public class OverviewData
        {
            public int TotalFlights { get; set; }
            public int DelayedFlights { get; set; }
            public int ActiveAircrafts { get; set; }
            public int TotalDisruptions { get; set; }
            public string? OnTimePerformance { get; set; }
        }

        public class DisruptionGroup
        {
            public string? Type { get; set; }
            public int Count { get; set; }
        }

        public class RouteCount
        {
            public string? Route { get; set; }
            public int Count { get; set; }
        }
    }
}
