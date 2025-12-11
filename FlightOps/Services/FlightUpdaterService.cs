using FlightOps.Context;
using FlightOps.Hubs;
using FlightOps.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class FlightUpdaterService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHubContext<FlightHub> _hub;
        private readonly Random _rand = new();

        public FlightUpdaterService(IServiceScopeFactory scopeFactory, IHubContext<FlightHub> hub)
        {
            _scopeFactory = scopeFactory;
            _hub = hub;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<FlightOpsDbContext>();

                // Get active flights (Scheduled or Departed)
                var flights = await db.Flights
                    .Where(f => f.Status == "Scheduled" || f.Status == "Departed")
                    .ToListAsync(stoppingToken);

                foreach (var flight in flights)
                {
                    // Find or create telemetry
                    var telemetry = await db.Set<FlightTelemetry>()
                        .FirstOrDefaultAsync(t => t.FlightId == flight.Id, stoppingToken);

                    if (telemetry == null)
                    {
                        telemetry = new FlightTelemetry
                        {
                            FlightId = flight.Id,
                            Latitude = 26.27 + _rand.NextDouble() * 0.3,
                            Longitude = 50.64 + _rand.NextDouble() * 0.3,
                            Altitude = 0,
                            Speed = 0
                        };
                        db.Add(telemetry);
                    }

                    if (flight.Status == "Departed")
                    {
                        telemetry.Altitude = 30000 + _rand.Next(4000);
                        telemetry.Speed = 420 + _rand.Next(60);
                        telemetry.Latitude += (_rand.NextDouble() - 0.5) * 0.15;
                        telemetry.Longitude += (_rand.NextDouble() - 0.5) * 0.15;
                    }

                    telemetry.LastUpdated = DateTime.UtcNow;

                    // Send live update to connected clients
                    await _hub.Clients.All.SendAsync("UpdateFlightTelemetry", new
                    {
                        flight.Id,
                        flight.FlightNumber,
                        flight.DepartureAirport,
                        flight.ArrivalAirport,
                        flight.Status,
                        telemetry.Latitude,
                        telemetry.Longitude,
                        telemetry.Altitude,
                        telemetry.Speed,
                        telemetry.LastUpdated
                    }, cancellationToken: stoppingToken);
                }

                await db.SaveChangesAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
}
