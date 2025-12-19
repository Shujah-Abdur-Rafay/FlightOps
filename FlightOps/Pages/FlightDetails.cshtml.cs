using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Pages
{
    public class FlightDetailsModel : PageModel
    {
        private readonly FlightOpsDbContext _context;

        public FlightDetailsModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        public Flight Flight { get; set; } = null!;
        public List<Disruption> Disruptions { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Flight = await _context.Flights.FirstOrDefaultAsync(f => f.Id == id);
            if (Flight == null) return NotFound();

            Disruptions = await _context.Disruptions
                .Where(d => d.FlightId == id)
                .OrderByDescending(d => d.ReportedAt)
                .ToListAsync();

            return Page();
        }
    }
}
