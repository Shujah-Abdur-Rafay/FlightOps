using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly FlightOpsDbContext _context;

    public DashboardController(FlightOpsDbContext context)
    {
        _context = context;
    }

    // ================================
    // ON-TIME PERFORMANCE + DELAYS
    // ================================
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var total = await _context.Flights.CountAsync();

        var delayed = await _context.Flights
            .Where(f => f.DelayMinutes != null && f.DelayMinutes > 15)
            .CountAsync();

        var cancelled = await _context.Flights
            .Where(f => f.Status == "Cancelled")
            .CountAsync();

        var onTime = total - delayed - cancelled;

        double percentage = total == 0 ? 0 : Math.Round((onTime * 100.0) / total, 1);

        return Ok(new
        {
            TotalFlights = total,
            DelayedFlights = delayed,
            CancelledFlights = cancelled,
            OnTimePerformance = percentage
        });
    }

    // ================================
    // FLIGHTS BY ROUTE
    // ================================
    [HttpGet("routes")]
    public async Task<IActionResult> GetRoutes()
    {
        var routes = await _context.Flights
            .GroupBy(f => new { f.DepartureAirport, f.ArrivalAirport })
            .Select(g => new
            {
                Route = g.Key.DepartureAirport + " → " + g.Key.ArrivalAirport,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(routes);
    }

    // ================================
    // ACTIVE DISRUPTIONS (LATEST FIRST)
    // ================================
    [HttpGet("active-disruptions")]
    public async Task<IActionResult> GetActiveDisruptions()
    {
        var disruptions = await _context.Disruptions
            .Include(d => d.Flight)
            .OrderByDescending(d => d.ReportedAt) // FIXED
            .Take(20)
            .Select(d => new
            {
                d.DisruptionId,
                d.Type,
                d.Description,
                d.ReportedAt,     // FIXED
                d.ResolvedAt,
                FlightNumber = d.Flight.FlightNumber,
                From = d.Flight.DepartureAirport,
                To = d.Flight.ArrivalAirport
            })
            .ToListAsync();

        return Ok(disruptions);
    }

    // ================================
    // DISRUPTIONS BY TYPE
    // ================================
    [HttpGet("disruptions-by-type")]
    public async Task<IActionResult> GetDisruptionTypes()
    {
        var data = await _context.Disruptions
            .GroupBy(d => d.Type)
            .Select(g => new
            {
                Type = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        return Ok(data);
    }
}
