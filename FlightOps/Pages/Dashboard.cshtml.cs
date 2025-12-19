using System.Collections.Generic;
using System.Linq;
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

        // ================== PUBLIC PROPERTIES ==================
        public OverviewData Overview { get; set; } = new();
        public List<StatusCount> StatusCounts { get; set; } = new();
        public List<DelayReasonGroup> DelayReasons { get; set; } = new();

        // ================== PAGE LOAD ==================
        public async Task OnGetAsync()
        {
            var today = DateTime.UtcNow.Date;
            var fromDate = today.AddDays(-7);

            // ================== FLIGHTS (TODAY) ==================
            var flightsToday = await _context.Flights
                .AsNoTracking()
                .Where(f =>
                    f.ScheduledDeparture.HasValue &&
                    f.ScheduledDeparture.Value.Date == today)
                .ToListAsync();

            var arrivedFlights = flightsToday
                .Where(f => f.Status == "Arrived")
                .ToList();

            var activeFlights = flightsToday
                .Where(f =>
                    f.Status == "Boarding" ||
                    f.Status == "Departed" ||
                    f.Status == "Enroute")
                .ToList();

            var delayedFlights = flightsToday
                .Where(f =>
                    (f.DelayMinutes ?? 0) >= 15 &&
                    f.Status != "Arrived")
                .ToList();

            // ================== KPI OVERVIEW ==================
            Overview = new OverviewData
            {
                TotalFlights = flightsToday.Count,
                ActiveAircrafts = activeFlights.Count,
                DelayedFlights = delayedFlights.Count,
                TotalDisruptions = 0, // set later
                OnTimePerformance = arrivedFlights.Count == 0
                    ? "N/A"
                    : $"{Math.Round(
                        arrivedFlights.Count(f => (f.DelayMinutes ?? 0) < 15)
                        * 100.0 / arrivedFlights.Count, 1)}%",
                TimeWindow = $"{today:dd MMM yyyy} | 00:00 – 23:59"
            };

            // ================== DELAY REASONS (LAST 7 DAYS) ==================
            var disruptions = await _context.Disruptions
                .AsNoTracking()
.Where(d => d.ReportedAt.Date >= fromDate)
                .ToListAsync();

            Overview.TotalDisruptions = disruptions.Count;

            DelayReasons = disruptions
                .GroupBy(d =>
                    string.IsNullOrWhiteSpace(d.Type)
                        ? "Other"
                        : d.Type!)
                .Select(g => new DelayReasonGroup
                {
                    Reason = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count)
                .ToList();

            // ================== FLIGHT STATUS BREAKDOWN (TODAY) ==================
            StatusCounts = flightsToday
                .Where(f => !string.IsNullOrWhiteSpace(f.Status))
                .GroupBy(f => f.Status!)
                .Select(g => new StatusCount
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(s => s.Count)
                .ToList();
        }

        // ================== DTOs ==================
        public class OverviewData
        {
            public int TotalFlights { get; set; }
            public int DelayedFlights { get; set; }
            public int ActiveAircrafts { get; set; }
            public int TotalDisruptions { get; set; }
            public string OnTimePerformance { get; set; } = "N/A";
            public string TimeWindow { get; set; } = string.Empty;
        }

        public class RouteCount
        {
            public string Route { get; set; } = string.Empty;
            public int Count { get; set; }
        }

        public class DelayReasonGroup
        {
            public string Reason { get; set; } = string.Empty;
            public int Count { get; set; }
        }

        public class StatusCount
        {
            public string Status { get; set; } = string.Empty;
            public int Count { get; set; }
        }

    }
}
