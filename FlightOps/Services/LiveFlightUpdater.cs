using FlightOps.Context;
using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class LiveFlightUpdater : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public LiveFlightUpdater(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<FlightOpsDbContext>();

                var now = DateTime.UtcNow;

                // 🔥 ONLY UPDATE FLIGHTS AROUND "NOW"
                var flights = await db.Flights
                    .Where(f =>
                        f.ScheduledDeparture != null &&
                        f.ScheduledArrival != null &&
                        f.ScheduledDeparture <= now.AddHours(6) &&
                        f.ScheduledArrival >= now.AddHours(-6)
                    )
                    .ToListAsync(stoppingToken);

                foreach (var f in flights)
                {
                    var delay = f.DelayMinutes ?? 0;

                    var dep = f.ScheduledDeparture!.Value.AddMinutes(delay);
                    var arr = f.ScheduledArrival!.Value.AddMinutes(delay);

                    if (now < dep.AddMinutes(-60))
                    {
                        f.Status = "Scheduled";
                        continue;
                    }

                    if (now < dep)
                    {
                        f.Status = "Boarding";
                        continue;
                    }

                    if (now < arr)
                    {
                        f.Status = "Departed";
                        f.ActualDeparture ??= dep;
                        continue;
                    }

                    // ===== ARRIVAL =====
                    if (f.Status != "Arrived")
                    {
                        f.Status = "Arrived";
                        f.ActualDeparture ??= dep;
                        f.ActualArrival ??= arr;

                        // ✅ AUTO-RESOLVE DISRUPTIONS
                        var disruptions = await db.Disruptions
                            .Where(d => d.FlightId == f.Id && d.ResolvedAt == null)
                            .ToListAsync(stoppingToken);

                        foreach (var d in disruptions)
                            d.ResolvedAt = now;
                    }
                }

                await db.SaveChangesAsync(stoppingToken);
                await Task.Delay(10000, stoppingToken);
            }
        }
    }
}
