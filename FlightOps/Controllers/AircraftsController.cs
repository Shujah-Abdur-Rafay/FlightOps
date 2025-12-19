using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;
using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AircraftsController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public AircraftsController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // GET: api/Aircrafts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var aircrafts = await _context.Aircrafts
                .OrderBy(a => a.Registration)
                .ToListAsync();

            return Ok(aircrafts);
        }

        // POST: api/Aircrafts/seed
        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            var data = new[]
            {
                new Models.Aircraft { Registration = "A9C-AB", Type = "Airbus A321neo", Status = "Active" },
                new Models.Aircraft { Registration = "A9C-AC", Type = "Boeing 787-9 Dreamliner", Status = "Active" },
                new Models.Aircraft { Registration = "A9C-AD", Type = "Airbus A320neo", Status = "Standby" },
                new Models.Aircraft { Registration = "A9C-AE", Type = "Airbus A321neo", Status = "Maintenance" }
            };

            await _context.Aircrafts.AddRangeAsync(data);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Aircrafts seeded successfully" });
        }
    }
}
