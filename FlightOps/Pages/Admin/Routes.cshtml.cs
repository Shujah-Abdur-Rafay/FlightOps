using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class RoutesModel : PageModel
    {
        private readonly FlightOpsDbContext _db;

        public RoutesModel(FlightOpsDbContext db)
        {
            _db = db;
        }

        public List<FixedRoute> Routes { get; set; } = new();

        [BindProperty]
        public FixedRoute NewRoute { get; set; } = new();

        [BindProperty]
        public Flight NewFlight { get; set; } = new();

        public async Task OnGetAsync()
        {
            Routes = await _db.FixedRoutes.ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Routes = await _db.FixedRoutes.ToListAsync();
                return Page();
            }

            // Check for duplicate flight number
            var exists = await _db.FixedRoutes.AnyAsync(r => r.FlightNumber == NewRoute.FlightNumber);
            if (exists)
            {
                ModelState.AddModelError("NewRoute.FlightNumber", "A route with this Flight Number already exists.");
                Routes = await _db.FixedRoutes.ToListAsync();
                return Page();
            }

            _db.FixedRoutes.Add(NewRoute);
            await _db.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var entity = await _db.FixedRoutes.FindAsync(id);

            if (entity != null)
            {
                _db.FixedRoutes.Remove(entity);
                await _db.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDispatchAsync(int id)
        {
            var route = await _db.FixedRoutes.FindAsync(id);
            if (route == null) return RedirectToPage();

            var flight = new Flight
            {
                FlightNumber = route.FlightNumber,
                DepartureAirport = route.Origin,
                ArrivalAirport = route.Destination,
                ScheduledDeparture = DateTime.UtcNow.AddHours(2),
                ScheduledArrival = DateTime.UtcNow.AddHours(5),
                Status = "Scheduled",
                Remarks = "Manually dispatched via Route Control"
            };

            _db.Flights.Add(flight);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Track", new { flightNumber = flight.FlightNumber });
        }

        public async Task<IActionResult> OnPostManualFlightAsync()
        {
            if (string.IsNullOrEmpty(NewFlight.FlightNumber)) return RedirectToPage();

            NewFlight.ScheduledDeparture ??= DateTime.UtcNow;
            NewFlight.ScheduledArrival ??= DateTime.UtcNow.AddHours(3);
            NewFlight.Status = "Scheduled";
            NewFlight.Remarks = "Directly added via Ops Dashboard";

            _db.Flights.Add(NewFlight);
            await _db.SaveChangesAsync();

            return RedirectToPage("/Track", new { flightNumber = NewFlight.FlightNumber });
        }
    }
}
