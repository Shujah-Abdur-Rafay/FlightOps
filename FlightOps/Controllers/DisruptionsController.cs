using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DisruptionsController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public DisruptionsController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // ============================
        // GET: api/Disruptions
        // Active disruptions only
        // ============================
        [HttpGet]
        public async Task<IActionResult> GetActive()
        {
            var disruptions = await _context.Disruptions
                .Where(d => d.ResolvedAt == null)
                .OrderByDescending(d => d.ReportedAt)
                .Select(d => new
                {
                    disruptionId = d.DisruptionId,
                    flightId = d.FlightId,
                    flightNumber = d.Flight.FlightNumber,
                    type = d.Type,
                    severity = d.Severity,
                    description = d.Description,
                    reportedAt = d.ReportedAt
                })
                .ToListAsync();

            return Ok(disruptions);
        }

        // ============================
        // PUT: api/Disruptions/{id}/acknowledge
        // ============================
        [HttpPut("{id}/acknowledge")]
        public async Task<IActionResult> Acknowledge(int id)
        {
            var disruption = await _context.Disruptions.FindAsync(id);
            if (disruption == null)
                return NotFound();

            disruption.ResolvedAt = DateTime.UtcNow;
            disruption.ResolvedBy = "Operations";

            await _context.SaveChangesAsync();

            return Ok(new { message = "Disruption acknowledged" });
        }

        // ============================
        // POST: api/Disruptions/seed
        // Generates realistic random disruptions
        // ============================
        [HttpPost("seed")]
        public async Task<IActionResult> SeedRandom()
        {
            var rand = new Random();

            // Only flights near operation window
            var flights = await _context.Flights
                .Where(f =>
                    f.ScheduledDeparture >= DateTime.UtcNow.AddHours(-2) &&
                    f.ScheduledDeparture <= DateTime.UtcNow.AddHours(8))
                .ToListAsync();

            if (!flights.Any())
                return Ok(new { message = "No eligible flights found for disruption seeding" });

            var disruptionTemplates = new[]
            {
                new { Type = "Delay", Severity = "Low", Description = "Minor ATC congestion" },
                new { Type = "Delay", Severity = "Medium", Description = "Late inbound aircraft" },
                new { Type = "Weather", Severity = "Medium", Description = "Adverse weather at destination" },
                new { Type = "Technical", Severity = "High", Description = "Additional technical inspection required" },
                new { Type = "Crew", Severity = "Low", Description = "Crew duty time adjustment" }
            };

            var selectedFlights = flights
                .OrderBy(_ => rand.Next())
                .Take(rand.Next(3, 7)); // realistic number

            foreach (var flight in selectedFlights)
            {
                // Skip if active disruption already exists
                bool alreadyDisrupted = await _context.Disruptions
                    .AnyAsync(d => d.FlightId == flight.Id && d.ResolvedAt == null);

                if (alreadyDisrupted)
                    continue;

                var template = disruptionTemplates[rand.Next(disruptionTemplates.Length)];

                _context.Disruptions.Add(new Disruption
                {
                    FlightId = flight.Id,
                    Type = template.Type,
                    Severity = template.Severity,
                    Description = template.Description,
                    ReportedAt = DateTime.UtcNow.AddMinutes(-rand.Next(5, 90)),
                    ResolvedAt = null,
                    ResolvedBy = null
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Random disruptions generated successfully" });
        }
    }
}
