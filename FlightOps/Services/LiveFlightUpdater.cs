using FlightOps.Context;
using FlightOps.Hubs;
using FlightOps.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class LiveFlightUpdater : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHubContext<FlightOpsHub> _hub;
        private readonly ILogger<LiveFlightUpdater> _logger;

        public LiveFlightUpdater(
            IServiceScopeFactory scopeFactory,
            IHubContext<FlightOpsHub> hub,
            ILogger<LiveFlightUpdater> logger)
        {
            _scopeFactory = scopeFactory;
            _hub = hub;
            _logger = logger;
        }

        public static int CalculateDelay(DateTime scheduled, DateTime actual)
        {
            return (int)(actual - scheduled).TotalMinutes;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("✅ LiveFlightUpdater running...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<FlightOpsDbContext>();

                    int totalFlights = await db.Flights.CountAsync(stoppingToken);
                    int delayedFlights = await db.Flights.CountAsync(f => f.Status == "Delayed", stoppingToken);
                    int activeAircraft = await db.Aircrafts.CountAsync(a => a.Status == "Active", stoppingToken);
                    double otp = totalFlights == 0 ? 0 :
                        Math.Round(100.0 * (totalFlights - delayedFlights) / totalFlights, 2);

                    var disruptions = await db.Disruptions
                        .GroupBy(d => d.Type)
                        .Select(g => new { g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.Key, x => x.Count, stoppingToken);

                    var routes = await db.Flights
                        .GroupBy(f => f.DepartureAirport + " → " + f.ArrivalAirport)
                        .Select(g => new { g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.Key, x => x.Count, stoppingToken);

                    var summary = new DashboardSummary(
                        totalFlights,
                        delayedFlights,
                        activeAircraft,
                        otp,
                        disruptions,
                        routes
                    );

                    await _hub.Clients.All.SendAsync("ReceiveDashboardUpdate", summary, cancellationToken: stoppingToken);

                    _logger.LogInformation("📡 Dashboard pushed at {time}", DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating dashboard");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }
    }
}
