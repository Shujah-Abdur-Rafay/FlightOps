using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;
using FlightOps.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace FlightOps.Services
{
    public class DataSimulator : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DataSimulator> _logger;
        private readonly Random _random = new();

        private readonly string[] _disruptionTypes =
            { "Weather", "Technical", "Air Traffic Control", "Security", "Crew Availability", "Late Arrival of Inbound" };

        private readonly string[] _disruptionSeverities = { "Low", "Medium", "High", "Critical" };

        public DataSimulator(IServiceScopeFactory scopeFactory, ILogger<DataSimulator> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🟢 FlightOps Data Simulator running...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<FlightOpsDbContext>();

                    var now = DateTime.UtcNow;

                    // 1. Maintain a rolling window of flights
                    var flights = await db.Flights
                        .Where(f => f.ScheduledDeparture.HasValue && f.ScheduledDeparture.Value.Date == now.Date)
                        .ToListAsync(stoppingToken);

                    foreach (var f in flights)
                    {
                        if (f.Status == "Cancelled" || f.Status == "Arrived") continue;

                        var schedDep = f.ScheduledDeparture!.Value;
                        var schedArr = f.ScheduledArrival!.Value;
                        var delay = f.DelayMinutes ?? 0;

                        var actualDep = schedDep.AddMinutes(delay);
                        var actualArr = schedArr.AddMinutes(delay);

                        // Status transitions
                        if (now >= actualDep && now < actualArr)
                        {
                            if (f.Status != "Departed" && f.Status != "Enroute")
                            {
                                f.Status = "Departed";
                                f.ActualDeparture = actualDep;
                                
                                // Randomly inject a Mid-air disruption
                                if (_random.NextDouble() < 0.05) // 5% chance
                                {
                                    InjectDisruption(db, f, "Technical", "High", "Mechanical issue reported in-flight. Monitoring systems.");
                                }
                            }
                            else if (now > actualDep.AddMinutes(15))
                            {
                                f.Status = "Enroute";
                            }
                        }
                        else if (now >= actualArr)
                        {
                            if (f.Status != "Arrived")
                            {
                                f.Status = "Arrived";
                                f.ActualArrival = actualArr;
                                f.Remarks = "Landed on time";
                                if (delay > 15) f.Remarks = $"Landed with {delay}m delay";
                            }
                        }
                        else if (now >= actualDep.AddMinutes(-45))
                        {
                            if (f.Status == "Scheduled") f.Status = "Boarding";
                        }

                        // Randomly inject delays for Scheduled flights
                        if (f.Status == "Scheduled" && _random.NextDouble() < 0.02)
                        {
                            int extraDelay = _random.Next(15, 60);
                            f.DelayMinutes = (f.DelayMinutes ?? 0) + extraDelay;
                            f.Remarks = "Anticipated delay due to ground handling";
                            
                            InjectDisruption(db, f, "Operational", "Medium", "Ground equipment shortage impacting departure window.");
                        }
                    }

                    // 2. Randomly cancel a flight (rarely)
                    if (_random.NextDouble() < 0.005)
                    {
                        var target = flights.FirstOrDefault(f => f.Status == "Scheduled" || f.Status == "Boarding");
                        if (target != null)
                        {
                            target.Status = "Cancelled";
                            target.Remarks = "Flight cancelled due to fleet optimization";
                            InjectDisruption(db, target, "Commercial", "High", "Commercial cancellation. Passengers re-booked on GF772.");
                        }
                    }

                    await db.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Simulation cycle failed");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        private void InjectDisruption(FlightOpsDbContext db, Flight flight, string type, string severity, string desc)
        {
            db.Disruptions.Add(new Disruption
            {
                FlightId = flight.Id,
                Type = type,
                Severity = severity,
                Description = desc,
                ReportedAt = DateTime.UtcNow
            });
        }
    }
}
