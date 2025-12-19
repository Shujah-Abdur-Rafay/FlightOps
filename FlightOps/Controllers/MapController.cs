using System.Collections.Generic;
using System.Linq;
using FlightOps.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Controllers
{
    [ApiController]
    [Route("api/map")]
    [Authorize]
    public class MapController : ControllerBase
    {
        private readonly FlightOpsDbContext _context;

        public MapController(FlightOpsDbContext context)
        {
            _context = context;
        }

        [HttpGet("airborne")]
        public async Task<IActionResult> GetAirborneFlights()
        {
            var now = DateTime.UtcNow;

            var flights = await _context.Flights
                .AsNoTracking()
                .Where(f =>
                    f.Status == "Departed" ||
                    f.Status == "Enroute")
                .Join(
                    _context.Airports,
                    f => f.DepartureAirport,
                    a => a.AirportCode,
                    (f, dep) => new { f, dep }
                )
                .Join(
                    _context.Airports,
                    fd => fd.f.ArrivalAirport,
                    a => a.AirportCode,
                    (fd, arr) => new
                    {
                        fd.f.FlightNumber,
                        fd.f.Status,
                        fd.f.ScheduledDeparture,
                        fd.f.ScheduledArrival,
                        fd.f.DepartureAirport,
                        fd.f.ArrivalAirport,
                        depLat = fd.dep.Latitude,
                        depLng = fd.dep.Longitude,
                        arrLat = arr.Latitude,
                        arrLng = arr.Longitude
                    }
                )
                .ToListAsync();

            var airborneFlights = flights
                .Where(f =>
                    f.ScheduledDeparture != null &&
                    f.ScheduledArrival != null &&
                    f.depLat != null &&
                    f.arrLat != null &&
                    now >= f.ScheduledDeparture.Value &&
                    now < f.ScheduledArrival.Value) // 🔴 THIS LINE FIXES EVERYTHING
                .Select(f =>
                {
                    var totalMinutes =
                        (f.ScheduledArrival.Value - f.ScheduledDeparture.Value).TotalMinutes;

                    var elapsedMinutes =
                        Math.Max(0, (now - f.ScheduledDeparture.Value).TotalMinutes);

                    elapsedMinutes = Math.Min(elapsedMinutes, totalMinutes);

                    var remainingMinutes =
                        Math.Max(0, totalMinutes - elapsedMinutes);

                    var progress = elapsedMinutes / totalMinutes;

                    var lat = f.depLat.Value +
                              (f.arrLat.Value - f.depLat.Value) * progress;

                    var lng = f.depLng.Value +
                              (f.arrLng.Value - f.depLng.Value) * progress;

                    return new
                    {
                        flightNumber = f.FlightNumber,
                        status = "EN ROUTE",
                        departureAirport = f.DepartureAirport,
                        arrivalAirport = f.ArrivalAirport,
                        latitude = lat,
                        longitude = lng,
                        progress = Math.Round(progress * 100, 1),
                        elapsedMinutes = Math.Round(elapsedMinutes),
                        remainingMinutes = Math.Round(remainingMinutes)
                    };
                });

            return Ok(airborneFlights);
        }
    }
}
