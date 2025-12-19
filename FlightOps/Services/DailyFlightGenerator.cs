using FlightOps.Context;
using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class DailyFlightGenerator
    {
        private readonly FlightOpsDbContext _context;
        private readonly Random _rng = new();

        public DailyFlightGenerator(FlightOpsDbContext context)
        {
            _context = context;
        }

        public async Task GenerateRollingFlightsAsync(bool seedRandomDisruptions = true)
        {
            var now = DateTime.UtcNow;
            var today = now.Date;
            var fromDate = today.AddDays(-1);
            var toDate = today.AddDays(3);

            // 🔥 Remove old flights
            var oldFlights = await _context.Flights
                .Where(f => f.ScheduledDeparture < fromDate)
                .ToListAsync();

            _context.Flights.RemoveRange(oldFlights);
            await _context.SaveChangesAsync();

            var routes = await _context.FixedRoutes.AsNoTracking().ToListAsync();
            if (!routes.Any()) return;

            foreach (var route in routes)
            {
                if (route.StdDepartureTime == null || route.StdArrivalTime == null)
                    continue;

                for (var day = fromDate; day <= toDate; day = day.AddDays(1))
                {
                    var schedDep = day.Add(route.StdDepartureTime.Value);
                    var schedArr = day.Add(route.StdArrivalTime.Value);

                    if (schedArr <= schedDep)
                        schedArr = schedArr.AddDays(1); // overnight flight

                    bool exists = await _context.Flights.AnyAsync(f =>
                        f.FlightNumber == route.FlightNumber &&
                        f.ScheduledDeparture == schedDep);

                    if (exists) continue;

                    var status = ResolveStatus(now, schedDep, schedArr, out int delay);

                    var flight = new Flight
                    {
                        FlightNumber = route.FlightNumber,
                        DepartureAirport = route.Origin,
                        ArrivalAirport = route.Destination,

                        ScheduledDeparture = schedDep,
                        ScheduledArrival = schedArr,

                        DelayMinutes = delay,
                        Status = status,

                        ActualDeparture = status is "Departed" or "Arrived"
                            ? schedDep.AddMinutes(delay)
                            : null,

                        ActualArrival = status == "Arrived"
                            ? schedArr.AddMinutes(delay)
                            : null,

                        Remarks = delay >= 15 ? "Delayed" : null
                    };

                    _context.Flights.Add(flight);

                    // ✈️ Disruptions only if delay is real
                    if (seedRandomDisruptions && delay >= 15)
                    {
                        _context.Disruptions.Add(new Disruption
                        {
                            Flight = flight,
                            Type = delay > 45 ? "Technical" : "Operational",
                            Severity = delay > 60 ? "High" : "Medium",
                            Description = $"Delay {delay} minutes",
                            ReportedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

        // 🧠 REAL STATUS ENGINE
        private string ResolveStatus(
            DateTime now,
            DateTime schedDep,
            DateTime schedArr,
            out int delay)
        {
            delay = 0;

            if (now < schedDep.AddMinutes(-45))
                return "Scheduled";

            if (now >= schedDep.AddMinutes(-45) && now < schedDep)
                return "Boarding";

            if (now >= schedDep && now < schedArr)
            {
                delay = _rng.Next(0, 75);
                return "Departed";
            }

            delay = _rng.Next(0, 60);
            return "Arrived";
        }
    }
}
