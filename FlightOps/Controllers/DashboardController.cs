using FlightOps.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public DashboardController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // =====================================
        // SUMMARY: TOTAL / DELAY / ON-TIME
        // =====================================
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var total = await _context.Flights.AsNoTracking().CountAsync();

            var delayed = await _context.Flights
                .AsNoTracking()
                .Where(f => f.DelayMinutes.HasValue && f.DelayMinutes > 15)
                .CountAsync();

            var cancelled = await _context.Flights
                .AsNoTracking()
                .Where(f => f.Status == "Cancelled")
                .CountAsync();

            var onTime = Math.Max(0, total - delayed - cancelled);

            double percentage = total == 0
                ? 0
                : Math.Round((onTime * 100.0) / total, 1);

            return Ok(new
            {
                TotalFlights = total,
                DelayedFlights = delayed,
                CancelledFlights = cancelled,
                OnTimePerformance = percentage
            });
        }

        // =====================================
        // FLIGHTS BY ROUTE
        // =====================================
        [HttpGet("routes")]
        public async Task<IActionResult> GetRoutes()
        {
            var routes = await _context.Flights
                .AsNoTracking()
                .GroupBy(f => new { f.DepartureAirport, f.ArrivalAirport })
                .Select(g => new
                {
                    Route = g.Key.DepartureAirport + " → " + g.Key.ArrivalAirport,
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .ToListAsync();

            return Ok(routes);
        }

        // =====================================
        // ACTIVE DISRUPTIONS (SAFE VERSION)
        // =====================================
        [HttpGet("active-disruptions")]
        public async Task<IActionResult> GetActiveDisruptions()
        {
            var disruptions = await _context.Disruptions
                .AsNoTracking()
                .OrderByDescending(d => d.ReportedAt)
                .Take(20)
                .Select(d => new
                {
                    d.DisruptionId,
                    d.Type,
                    d.Description,
                    d.ReportedAt,
                    d.ResolvedAt,
                    d.Severity,

                    // SAFE navigation access
                    FlightNumber = _context.Flights
                        .Where(f => f.Id == d.FlightId)
                        .Select(f => f.FlightNumber)
                        .FirstOrDefault(),

                    From = _context.Flights
                        .Where(f => f.Id == d.FlightId)
                        .Select(f => f.DepartureAirport)
                        .FirstOrDefault(),

                    To = _context.Flights
                        .Where(f => f.Id == d.FlightId)
                        .Select(f => f.ArrivalAirport)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(disruptions);
        }

        // =====================================
        // DISRUPTIONS BY TYPE
        // =====================================
        [HttpGet("disruptions-by-type")]
        public async Task<IActionResult> GetDisruptionTypes()
        {
            var data = await _context.Disruptions
                .AsNoTracking()
                .GroupBy(d => d.Type)
                .Select(g => new
                {
                    Type = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count)
                .ToListAsync();

            return Ok(data);
        }
    }
}
