using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;
using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AirportsController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public AirportsController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // GET: api/Airports
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var airports = await _context.Airports
                .OrderBy(a => a.AirportCode)
                .ToListAsync();

            return Ok(airports);
        }

        // POST: api/Airports/seed
        [HttpPost("seed")]
        public async Task<IActionResult> Seed()
        {
            var data = new[]
            {
                new Models.Airport { AirportCode = "BAH", Name = "Bahrain International Airport", City = "Manama", Country = "Bahrain", TimeZone = "Asia/Bahrain" },
                new Models.Airport { AirportCode = "DXB", Name = "Dubai International Airport", City = "Dubai", Country = "UAE", TimeZone = "Asia/Dubai" },
                new Models.Airport { AirportCode = "LHR", Name = "London Heathrow Airport", City = "London", Country = "United Kingdom", TimeZone = "Europe/London" },
                new Models.Airport { AirportCode = "DEL", Name = "Indira Gandhi International Airport", City = "New Delhi", Country = "India", TimeZone = "Asia/Kolkata" },
                new Models.Airport { AirportCode = "BOM", Name = "Chhatrapati Shivaji Maharaj International Airport", City = "Mumbai", Country = "India", TimeZone = "Asia/Kolkata" },
                new Models.Airport { AirportCode = "ATH", Name = "Athens International Airport", City = "Athens", Country = "Greece", TimeZone = "Europe/Athens" }
            };

            await _context.Airports.AddRangeAsync(data);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Airports seeded successfully" });
        }
    }
}
