using FlightOps.Context;
using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class FixedRouteInitializer
    {
        private readonly FlightOpsDbContext _context;

        public FixedRouteInitializer(FlightOpsDbContext context)
        {
            _context = context;
        }

        public async Task EnsureFixedRoutesExistAsync()
        {
            if (await _context.FixedRoutes.AnyAsync())
                return;

            // Your provided Gulf Air routes list (GF flights)
            var routes = new (string flightNo, string origin, string dest)[]
            {
                // EUROPE
                ("GF001","BAH","LHR"),("GF002","LHR","BAH"),
                ("GF003","BAH","LGW"),("GF004","LGW","BAH"),
                ("GF005","BAH","MAN"),("GF006","MAN","BAH"),
                ("GF009","BAH","CDG"),("GF010","CDG","BAH"),
                ("GF011","BAH","FRA"),("GF012","FRA","BAH"),
                ("GF015","BAH","FCO"),("GF016","FCO","BAH"),
                ("GF019","BAH","MXP"),("GF020","MXP","BAH"),
                ("GF031","BAH","ATH"),("GF032","ATH","BAH"),
                ("GF043","BAH","IST"),("GF044","IST","BAH"),

                // AFRICA
                ("GF065","BAH","CMN"),("GF066","CMN","BAH"),
                ("GF079","BAH","CAI"),("GF080","CAI","BAH"),

                // NORTH AMERICA
                ("GF090","BAH","JFK"),("GF091","JFK","BAH"),

                // GCC & MIDDLE EAST
                ("GF500","BAH","DXB"),("GF501","DXB","BAH"),
                ("GF540","BAH","AUH"),("GF541","AUH","BAH"),
                ("GF520","BAH","DOH"),("GF521","DOH","BAH"),
                ("GF210","BAH","KWI"),("GF211","KWI","BAH"),
                ("GF560","BAH","MCT"),("GF561","MCT","BAH"),
                ("GF160","BAH","RUH"),("GF161","RUH","BAH"),
                ("GF170","BAH","JED"),("GF171","JED","BAH"),
                ("GF180","BAH","MED"),("GF181","MED","BAH"),
                ("GF075","BAH","AMM"),("GF076","AMM","BAH"),
                ("GF077","BAH","BGW"),("GF078","BGW","BAH"),
                ("GF081","BAH","GYD"),("GF082","GYD","BAH"),

                // INDIA
                ("GF110","BAH","BOM"),("GF111","BOM","BAH"),
                ("GF130","BAH","DEL"),("GF131","DEL","BAH"),
                ("GF280","BAH","BLR"),("GF281","BLR","BAH"),
                ("GF052","BAH","MAA"),("GF053","MAA","BAH"),
                ("GF270","BAH","HYD"),("GF271","HYD","BAH"),
                ("GF260","BAH","COK"),("GF261","COK","BAH"),
                ("GF262","BAH","TRV"),("GF263","TRV","BAH"),
                ("GF284","BAH","GOI"),("GF285","GOI","BAH"),

                // PAKISTAN
                ("GF771","BAH","KHI"),("GF772","KHI","BAH"),
                ("GF765","BAH","LHE"),("GF766","LHE","BAH"),
                ("GF773","BAH","ISB"),("GF774","ISB","BAH"),

                // ASIA
                ("GF151","BAH","MLE"),("GF152","MLE","BAH"),
                ("GF150","BAH","BKK"),
                ("GF165","BAH","SIN"),("GF166","SIN","BAH"),
                ("GF156","BAH","MNL"),("GF157","MNL","BAH"),
                ("GF188","BAH","PVG"),("GF189","PVG","BAH"),
            };

            var entities = new List<FixedRoute>();

            foreach (var r in routes)
            {
                // Fixed deterministic times per flight number
                var dep = TimeForFlight(r.flightNo, isDeparture: true);
                var arr = TimeForFlight(r.flightNo, isDeparture: false);

                // Ensure arrival time is not equal to departure time
                if (arr == dep) arr = dep.Add(TimeSpan.FromHours(2));

                entities.Add(new FixedRoute
                {
                    FlightNumber = r.flightNo,
                    Origin = r.origin,
                    Destination = r.dest,
                    StdDepartureTime = dep,
                    StdArrivalTime = arr
                });
            }

            _context.FixedRoutes.AddRange(entities);
            await _context.SaveChangesAsync();
        }

        private static TimeSpan TimeForFlight(string flightNo, bool isDeparture)
        {
            // Stable schedule: hash flight number -> time slots
            // Departure slots cover the day like real airline timetables.
            int n = 0;
            foreach (var ch in flightNo)
                n = (n * 31) + ch;

            n = Math.Abs(n);

            var depSlots = new[]
            {
                new TimeSpan(0, 30, 0),
                new TimeSpan(2, 10, 0),
                new TimeSpan(5, 45, 0),
                new TimeSpan(8, 20, 0),
                new TimeSpan(11, 10, 0),
                new TimeSpan(13, 40, 0),
                new TimeSpan(16, 15, 0),
                new TimeSpan(18, 55, 0),
                new TimeSpan(21, 35, 0),
                new TimeSpan(23, 10, 0)
            };

            var dep = depSlots[n % depSlots.Length];

            // Arrival is “fixed” too, derived from flight number (not random)
            var durationMins = 60 + (n % 420); // 1h .. 8h
            var arr = dep.Add(TimeSpan.FromMinutes(durationMins));

            // Keep inside 0..24h range
            if (arr.TotalHours >= 24) arr = arr.Subtract(TimeSpan.FromHours(24));

            return isDeparture ? dep : arr;
        }
    }
}
