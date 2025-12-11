using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Pages
{
    public class FlightsModel : PageModel
    {
        private readonly FlightOpsDbContext _context;

        public FlightsModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        public List<Flight> Flights { get; set; } = new();
        public string? StatusFilter { get; set; }

        public async Task OnGetAsync(string? status)
        {
            StatusFilter = status;
            var query = _context.Flights.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(f => f.Status == status);

            Flights = await query
                .OrderByDescending(f => f.ScheduledDeparture)
                .Take(100)
                .ToListAsync();
        }
    }
}
