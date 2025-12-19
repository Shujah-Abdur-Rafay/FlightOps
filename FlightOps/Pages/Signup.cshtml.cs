using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightOps.Context;
using FlightOps.Models;
using Microsoft.AspNetCore.Authorization;

namespace FlightOps.Pages
{
    [AllowAnonymous]
    public class SignupModel : PageModel
    {
        private readonly FlightOpsDbContext _context;

        public SignupModel(FlightOpsDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Passwords do not match.");
                return Page();
            }

            // Check if user already exists
            var existingUser = await _context.Users.AnyAsync(u => u.Username.ToLower() == Username.ToLower());
            if (existingUser)
            {
                ModelState.AddModelError(string.Empty, "Username is already taken.");
                return Page();
            }

            // Create new user with "User" role
            var user = new User
            {
                Username = Username,
                Password = Password, // In a real app, hash this!
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Account created successfully! Please sign in.";
            return RedirectToPage("/Login");
        }
    }
}
