using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FlightOps.Context;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Authorize]
    public class FlightsController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public FlightsController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // =====================================
        // GET: api/Flights
        // Returns ALL operational flights
        // =====================================
        [HttpGet]
        public async Task<IActionResult> GetAllFlights()
        {
            var flights = await _context.Flights
                .AsNoTracking()
                .OrderBy(f => f.ScheduledDeparture)
                .ToListAsync();

            return Ok(flights);
        }

        // =====================================
        // GET: api/Flights/active
        // Returns flights that are currently operating
        // =====================================
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveFlights()
        {
            var activeFlights = await _context.Flights
                .AsNoTracking()
                .Where(f =>
                    f.Status != "Cancelled" &&
                    f.Status != "Arrived"
                )
                .OrderBy(f => f.ScheduledDeparture)
                .ToListAsync();

            return Ok(activeFlights);
        }

        // =====================================
        // GET: api/Flights/{flightNumber}
        // Returns status of a specific flight
        // =====================================
        [HttpGet("{flightNumber}")]
        public async Task<IActionResult> GetByFlightNumber(string flightNumber)
        {
            var flight = await _context.Flights
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);

            if (flight == null)
                return NotFound(new { message = "Flight not found" });

            return Ok(flight);
        }
    }
}
