using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DisruptionsController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public DisruptionsController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // GET: api/Disruptions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var disruptions = await _context.Disruptions
                .OrderByDescending(d => d.ReportedAt)
                .Take(20)
                .ToListAsync();

            return Ok(disruptions);
        }

        // PUT: api/Disruptions/{id}/acknowledge
        [HttpPut("{id}/acknowledge")]
        public async Task<IActionResult> Acknowledge(int id)
        {
            var disruption = await _context.Disruptions.FindAsync(id);
            if (disruption == null)
                return NotFound();

            disruption.Severity = "Acknowledged";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Disruption acknowledged" });
        }

        // POST: api/Disruptions/seed  → creates random disruptions (no input)
        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            var rand = new Random();
            var flights = await _context.Flights.ToListAsync();
            var types = new[] { "ATC", "Technical", "Weather", "Passenger" };

            foreach (var f in flights.OrderBy(_ => rand.Next()).Take(5))
            {
                _context.Disruptions.Add(new Models.Disruption
                {
                    FlightId = f.Id,
                    Type = types[rand.Next(types.Length)],
                    Description = "Simulated operational disruption.",
                    Severity = rand.NextDouble() < 0.5 ? "High" : "Medium",
                    ReportedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Disruptions seeded successfully" });
        }
    }
}
