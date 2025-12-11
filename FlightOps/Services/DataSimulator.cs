using Microsoft.EntityFrameworkCore;
using FlightOps.Context;
using FlightOps.Models;

namespace FlightOps.Services
{
    public class DataSimulator : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DataSimulator> _logger;
        private readonly Random _random = new();

        // ✈ Real Gulf Air-like Route Frequencies (Daily)
        // Format: (From, To, BlockMinutes, DailyFrequency)
        private readonly (string From, string To, int Minutes, int Frequency)[] _routes =
        {
            // GCC
            ("BAH","DXB",80,7), ("DXB","BAH",70,7),
            ("BAH","KWI",70,5), ("KWI","BAH",65,5),
            ("BAH","RUH",85,4), ("RUH","BAH",75,4),
            ("BAH","DOH",50,4), ("DOH","BAH",45,4),
            ("BAH","JED",140,2), ("JED","BAH",130,2),
            ("BAH","MCT",70,2), ("MCT","BAH",65,2),

            // Africa / Levant
            ("BAH","CAI",190,2), ("CAI","BAH",185,2),
            ("BAH","AMM",190,1), ("AMM","BAH",185,1),

            // Europe
            ("BAH","LHR",420,1), ("LHR","BAH",400,1),
            ("BAH","FRA",380,1), ("FRA","BAH",360,1),
            ("BAH","CDG",390,1), ("CDG","BAH",365,1),
            ("BAH","AMS",390,1), ("AMS","BAH",370,1),

            // South Asia
            ("BAH","DEL",230,2), ("DEL","BAH",220,2),
            ("BAH","BOM",210,2), ("BOM","BAH",200,2),
            ("BAH","COK",230,1), ("COK","BAH",225,1),
            ("BAH","CCU",260,1), ("CCU","BAH",250,1),

            // Far East
            ("BAH","BKK",470,1), ("BKK","BAH",455,1),
            ("BAH","KUL",490,1), ("KUL","BAH",480,1),
            ("BAH","MNL",560,1), ("MNL","BAH",545,1)
        };

        private readonly string[] _disruptionTypes =
            { "ATC", "Technical", "Weather", "Passenger", "Crew" };

        public DataSimulator(IServiceScopeFactory scopeFactory, ILogger<DataSimulator> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🟢 DataSimulator running…");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<FlightOpsDbContext>();

                    // === 1️⃣ Remove old flights (> 12 hours old)
                    var cutoff = DateTime.UtcNow.AddHours(-12);
                    var oldFlights = await db.Flights
                        .Where(f => f.ScheduledDeparture < cutoff)
                        .ToListAsync(stoppingToken);

                    if (oldFlights.Any())
                    {
                        var oldIds = oldFlights.Select(f => f.Id).ToList();
                        var oldDisr = await db.Disruptions
                            .Where(d => d.FlightId != null && oldIds.Contains(d.FlightId.Value))
                            .ToListAsync(stoppingToken);

                        db.Disruptions.RemoveRange(oldDisr);
                        db.Flights.RemoveRange(oldFlights);
                    }

                    // === 2️⃣ Generate flights based on daily frequencies ===
                    int existingFlights = await db.Flights.CountAsync(stoppingToken);

                    if (existingFlights < 60)  // safety so system doesn't overload
                    {
                        foreach (var r in _routes)
                        {
                            for (int i = 0; i < r.Frequency; i++)
                            {
                                // Spread flights across the day
                                int offsetMinutes = _random.Next(0, 1440); // full 24h
                                var schedDep = DateTime.UtcNow.Date.AddMinutes(offsetMinutes);
                                var schedArr = schedDep.AddMinutes(r.Minutes);

                                // Delay + Status logic
                                int delay = 0;
                                string status = "Scheduled";

                                double p = _random.NextDouble();

                                if (p < 0.07) // 7% delayed
                                {
                                    delay = _random.Next(10, 35);
                                    status = "Delayed";
                                }
                                else if (p < 0.10) // 3% cancelled
                                {
                                    status = "Cancelled";
                                }

                                db.Flights.Add(new Flight
                                {
                                    FlightNumber = $"GF{_random.Next(1, 999):000}",
                                    DepartureAirport = r.From,
                                    ArrivalAirport = r.To,
                                    ScheduledDeparture = schedDep,
                                    ScheduledArrival = schedArr.AddMinutes(delay),
                                    Status = status,
                                    DelayMinutes = delay
                                });
                            }
                        }

                        await db.SaveChangesAsync(stoppingToken);
                    }

                    // === 3️⃣ Update all existing flights ===
                    var flights = await db.Flights.ToListAsync(stoppingToken);

                    foreach (var f in flights)
                    {
                        var schedDep = f.ScheduledDeparture!.Value;
                        var schedArr = f.ScheduledArrival!.Value;

                        double elapsedDep = (DateTime.UtcNow - schedDep).TotalMinutes;
                        double elapsedArr = (DateTime.UtcNow - schedArr).TotalMinutes;

                        // Assign Actual Departure once
                        if (elapsedDep >= 0 && f.ActualDeparture == null && f.Status != "Cancelled")
                        {
                            f.ActualDeparture = schedDep.AddMinutes(f.DelayMinutes ?? 0);
                        }

                        // === STATUS LOGIC ===
                        if (f.Status == "Cancelled")
                        {
                            continue;
                        }
                        else if (elapsedDep < -20)
                        {
                            f.Status = "Scheduled";
                        }
                        else if (elapsedDep >= -20 && elapsedDep < 0)
                        {
                            f.Status = (f.DelayMinutes > 0) ? "Delayed" : "Scheduled";
                        }
                        else if (elapsedDep >= 0 && elapsedArr < 0)
                        {
                            f.Status = "Departed"; // In-air
                        }
                        else
                        {
                            // === ARRIVED → Early / On-Time / Late logic ===
                            f.Status = "Arrived";

                            double category = _random.NextDouble();
                            int arrivalDelay = 0;

                            if (category < 0.50)             // 50% on-time
                                arrivalDelay = 0;
                            else if (category < 0.70)        // 20% early
                                arrivalDelay = _random.Next(-15, -5);
                            else if (category < 0.90)        // 20% slightly late
                                arrivalDelay = _random.Next(5, 15);
                            else                             // 10% delayed
                                arrivalDelay = _random.Next(15, 45);

                            f.DelayMinutes = arrivalDelay;
                            f.ActualArrival = schedArr.AddMinutes(arrivalDelay);
                        }
                    }

                    // === 4️⃣ Disruptions
                    var disruptions = await db.Disruptions.ToListAsync(stoppingToken);

                    foreach (var f in flights)
                    {
                        bool has = disruptions.Any(d => d.FlightId == f.Id);

                        bool need =
                            (f.Status == "Arrived" && (f.DelayMinutes ?? 0) >= 20) ||
                            f.Status == "Delayed" ||
                            f.Status == "Cancelled";

                        if (need && !has)
                        {
                            db.Disruptions.Add(new Disruption
                            {
                                FlightId = f.Id,
                                Type = _disruptionTypes[_random.Next(_disruptionTypes.Length)],
                                Severity = ((f.Status == "Cancelled") || (f.DelayMinutes ?? 0) > 25)
                                    ? "High"
                                    : "Medium",
                                Description = $"Ops Note: Disruption for {f.FlightNumber}",
                                ReportedAt = DateTime.UtcNow
                            });
                        }
                        else if (!need && has)
                        {
                            db.Disruptions.RemoveRange(disruptions.Where(d => d.FlightId == f.Id));
                        }
                    }

                    await db.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation("✈ Simulator tick @ {time} | Flights={count}",
                        DateTime.Now, flights.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Simulation error");
                }

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
