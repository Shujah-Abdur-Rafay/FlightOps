using FlightOps.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/db-live-flights")]
    [Authorize]
    public class DbLiveFlightsController : ControllerBase
    {
        private readonly FlightOpsDbContext _db;

        public DbLiveFlightsController(FlightOpsDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetLiveFlights()
        {
            var now = DateTime.UtcNow;

            var flights = await (
                from f in _db.Flights
                join dep in _db.Airports on f.DepartureAirport equals dep.AirportCode
                join arr in _db.Airports on f.ArrivalAirport equals arr.AirportCode
                where f.Status == "Departed" || f.Status == "Delayed"
                select new
                {
                    f.FlightNumber,
                    f.ScheduledDeparture,
                    f.ScheduledArrival,

                    DepLat = dep.Latitude,
                    DepLon = dep.Longitude,
                    ArrLat = arr.Latitude,
                    ArrLon = arr.Longitude,

                    From = dep.AirportCode,
                    To = arr.AirportCode
                }
            ).ToListAsync();

            var result = flights
                .Where(f =>
                    f.ScheduledDeparture != null &&
                    f.ScheduledArrival != null &&
                    f.ScheduledArrival > f.ScheduledDeparture
                )
                .Select(f =>
                {
                    var totalMinutes =
                        (f.ScheduledArrival!.Value - f.ScheduledDeparture!.Value)
                        .TotalMinutes;

                    var elapsed =
                        (now - f.ScheduledDeparture.Value).TotalMinutes;

                    var progress = Math.Clamp(elapsed / totalMinutes, 0, 1);

                    var lat = f.DepLat + (f.ArrLat - f.DepLat) * progress;
                    var lon = f.DepLon + (f.ArrLon - f.DepLon) * progress;

                    return new
                    {
                        f.FlightNumber,
                        Latitude = lat,
                        Longitude = lon,
                        Progress = Math.Round(progress * 100, 1),
                        f.From,
                        f.To
                    };
                });

            return Ok(result);
        }
    }
}
