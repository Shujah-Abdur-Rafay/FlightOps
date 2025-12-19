using System;
using System.ComponentModel.DataAnnotations;

namespace FlightOps.Models
{
    public class User
    {
        [Key]
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // "Admin" or "User"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
