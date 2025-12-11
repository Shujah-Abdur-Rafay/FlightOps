using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Pages
{
    public class DisruptionsModel : PageModel
    {
        private readonly FlightOpsDbContext _context;
        public DisruptionsModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        public List<Disruption> Disruptions { get; set; } = new();

        public async Task OnGetAsync()
        {
            Disruptions = await _context.Disruptions
                .Include(d => d.Flight)
                .OrderByDescending(d => d.ReportedAt)
                .ToListAsync();
        }
    }
}
