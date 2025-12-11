using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightsController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public FlightsController(FlightOpsDbContext context)
        {
            _context = context;
        }

        // GET: api/Flights
        [HttpGet]
        public async Task<IActionResult> GetAllFlights()
        {
            var flights = await _context.Flights
                .OrderBy(f => f.ScheduledDeparture)
                .ToListAsync();

            return Ok(flights);
        }

        // GET: api/Flights/active
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveFlights()
        {
            var active = await _context.Flights
                .Where(f => f.Status == "Departed" || f.Status == "Delayed")
                .OrderBy(f => f.ScheduledDeparture)
                .ToListAsync();

            return Ok(active);
        }

        // GET: api/Flights/{flightNumber}
        [HttpGet("{flightNumber}")]
        public async Task<IActionResult> GetByNumber(string flightNumber)
        {
            var flight = await _context.Flights
                .FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);

            if (flight == null)
                return NotFound(new { message = "Flight not found" });

            return Ok(flight);
        }

        // POST: api/Flights/seed  → generates random demo flights (no input required)
        [HttpPost("seed")]
        public async Task<IActionResult> SeedFlights()
        {
            var destinations = new[]
            {
        "LHR", "CDG", "FRA", "DXB", "DOH", "DEL", "BOM", "KHI", "CAI", "AMM",
        "MNL", "BKK", "MAA", "IST", "KWI", "JED", "RUH", "AUH", "SIN", "ATH"
    };

            var rand = new Random();
            var flights = new List<Models.Flight>();

            for (int i = 1; i <= 20; i++)
            {
                bool outbound = rand.NextDouble() < 0.7; // 70% outbound, 30% inbound
                var dep = outbound ? "BAH" : destinations[rand.Next(destinations.Length)];
                var arr = outbound ? destinations[rand.Next(destinations.Length)] : "BAH";

                var schedDep = DateTime.UtcNow.AddMinutes(rand.Next(-180, 240)); // past or upcoming 4h window
                var flightDuration = TimeSpan.FromHours(rand.Next(1, 8));
                var schedArr = schedDep.Add(flightDuration);

                var statusOptions = new[] { "Scheduled", "Departed", "Arrived", "Delayed", "Cancelled" };
                var status = statusOptions[rand.Next(statusOptions.Length)];

                // Automatically add delay if still Scheduled and departure time has passed
                int delay = 0;
                if (status == "Scheduled" && DateTime.UtcNow > schedDep)
                {
                    delay = (int)(DateTime.UtcNow - schedDep).TotalMinutes;
                    if (delay > 15) status = "Delayed";
                }

                flights.Add(new Models.Flight
                {
                    FlightNumber = $"GF{rand.Next(1, 999):000}",
                    DepartureAirport = dep,
                    ArrivalAirport = arr,
                    ScheduledDeparture = schedDep,
                    ScheduledArrival = schedArr,
                    DelayMinutes = delay,
                    Status = status
                });
            }

            _context.Flights.RemoveRange(_context.Flights);
            _context.Flights.AddRange(flights);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Seeded Gulf Air–style flights successfully", count = flights.Count });
        }

    }
}
