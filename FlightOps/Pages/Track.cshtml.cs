using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Pages
{
    public class TrackModel : PageModel
    {
        private readonly FlightOpsDbContext _context;

        public TrackModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        public string? SearchInput { get; set; }
        public List<Flight> Flights { get; set; } = new();

        public async Task OnGetAsync(string? flightNumber)
        {
            SearchInput = flightNumber;

            if (string.IsNullOrWhiteSpace(flightNumber))
                return;

            string input = flightNumber.Trim().ToUpper();
            string numbersOnly = input.Replace("GF", "", StringComparison.OrdinalIgnoreCase);
            string normalized = numbersOnly.TrimStart('0');
            if (normalized == "") normalized = "0";

            var all = await _context.Flights
                .OrderByDescending(f => f.ScheduledDeparture)
                .ToListAsync();

            var matches = all.Where(f =>
            {
                string fn = f.FlightNumber.ToUpper().Replace("GF", "");
                string normalizedFn = fn.TrimStart('0');

                return
                    fn == numbersOnly ||
                    normalizedFn == normalized ||
                    fn.EndsWith(numbersOnly) ||
                    normalizedFn.EndsWith(normalized);
            }).ToList();

            Flights = matches
                .OrderBy(f =>
                {
                    string fn = f.FlightNumber.ToUpper().Replace("GF", "");
                    string normalizedFn = fn.TrimStart('0');

                    if (fn == numbersOnly) return 0;
                    if (normalizedFn == normalized) return 1;
                    if (fn.EndsWith(numbersOnly)) return 2;
                    return 3;
                })
                .ToList();
        }
    }
}
