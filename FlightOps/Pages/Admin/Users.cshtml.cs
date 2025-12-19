using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly FlightOpsDbContext _context;

        public UsersModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        public List<User> Users { get; set; } = new();

        [BindProperty]
        public User NewUser { get; set; } = new();

        public async Task OnGetAsync()
        {
            Users = await _context.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (string.IsNullOrEmpty(NewUser.Username) || string.IsNullOrEmpty(NewUser.Password))
            {
                return RedirectToPage();
            }

            var existing = await _context.Users.AnyAsync(u => u.Username == NewUser.Username);
            if (existing) return RedirectToPage();

            NewUser.CreatedAt = DateTime.UtcNow;
            _context.Users.Add(NewUser);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string username)
        {
            var user = await _context.Users.FindAsync(username);
            if (user != null && user.Username.ToLower() != "admin")
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
