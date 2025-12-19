using FlightOps.Context;
using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class RouteValidationService
    {
        private readonly FlightOpsDbContext _db;

        public RouteValidationService(FlightOpsDbContext db)
        {
            _db = db;
        }

        // validate one flight
        public async Task ValidateFlightAsync(Flight flight)
        {
            // 1) Find fixed route for this flight number
            var fixedRoute = await _db.FixedRoutes
                .FirstOrDefaultAsync(r => r.FlightNumber == flight.FlightNumber);

            if (fixedRoute == null)
                return; // no route assigned → nothing to validate

            // 2) Check if actual route matches expected route
            bool originMismatch = flight.DepartureAirport != fixedRoute.Origin;
            bool destMismatch = flight.ArrivalAirport != fixedRoute.Destination;

            if (!originMismatch && !destMismatch)
                return; // Route is correct → no disruption

            // 3) Create disruption if mismatch found
            var disruption = new Disruption
            {
                FlightId = flight.Id,
                Type = "ROUTE VIOLATION",
                Severity = "High",
                Description = $"Flight {flight.FlightNumber} expected {fixedRoute.Origin}->{fixedRoute.Destination} but operated {flight.DepartureAirport}->{flight.ArrivalAirport}.",
                ReportedAt = DateTime.UtcNow
            };

            _db.Disruptions.Add(disruption);
            await _db.SaveChangesAsync();
        }

        // validate all flights when batch importing
        public async Task ValidateAllFlightsAsync()
        {
            var flights = await _db.Flights.ToListAsync();
            foreach (var flight in flights)
                await ValidateFlightAsync(flight);
        }
    }
}
