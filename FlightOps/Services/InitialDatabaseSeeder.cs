using System.Collections.Generic;
using FlightOps.Context;
using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Services
{
    public class InitialDatabaseSeeder
    {
        private readonly FlightOpsDbContext _context;

        public InitialDatabaseSeeder(FlightOpsDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedAirportsAsync();
            await SeedAircraftsAsync();
            await SeedUsersAsync();
        }

        private async Task SeedAirportsAsync()
        {
            if (await _context.Airports.AnyAsync()) return;

            var airports = new List<Airport>
            {
                new Airport { AirportCode = "BAH", Name = "Bahrain International", City = "Manama", Country = "Bahrain", Latitude = 26.2708, Longitude = 50.6331, TimeZone = "AST" },
                new Airport { AirportCode = "LHR", Name = "London Heathrow", City = "London", Country = "UK", Latitude = 51.4700, Longitude = -0.4543, TimeZone = "GMT" },
                new Airport { AirportCode = "LGW", Name = "London Gatwick", City = "London", Country = "UK", Latitude = 51.1481, Longitude = -0.1903, TimeZone = "GMT" },
                new Airport { AirportCode = "DXB", Name = "Dubai International", City = "Dubai", Country = "UAE", Latitude = 25.2532, Longitude = 55.3657, TimeZone = "GST" },
                new Airport { AirportCode = "AUH", Name = "Abu Dhabi International", City = "Abu Dhabi", Country = "UAE", Latitude = 24.4330, Longitude = 54.6511, TimeZone = "GST" },
                new Airport { AirportCode = "DOH", Name = "Hamad International", City = "Doha", Country = "Qatar", Latitude = 25.2731, Longitude = 51.6081, TimeZone = "AST" },
                new Airport { AirportCode = "KWI", Name = "Kuwait International", City = "Kuwait City", Country = "Kuwait", Latitude = 29.2266, Longitude = 47.9689, TimeZone = "AST" },
                new Airport { AirportCode = "RUH", Name = "King Khalid International", City = "Riyadh", Country = "Saudi Arabia", Latitude = 24.9576, Longitude = 46.6988, TimeZone = "AST" },
                new Airport { AirportCode = "JED", Name = "King Abdulaziz International", City = "Jeddah", Country = "Saudi Arabia", Latitude = 21.6796, Longitude = 39.1565, TimeZone = "AST" },
                new Airport { AirportCode = "CDG", Name = "Charles de Gaulle", City = "Paris", Country = "France", Latitude = 49.0097, Longitude = 2.5479, TimeZone = "CET" },
                new Airport { AirportCode = "FRA", Name = "Frankfurt Airport", City = "Frankfurt", Country = "Germany", Latitude = 50.0379, Longitude = 8.5622, TimeZone = "CET" },
                new Airport { AirportCode = "BOM", Name = "Chhatrapati Shivaji", City = "Mumbai", Country = "India", Latitude = 19.0896, Longitude = 72.8656, TimeZone = "IST" },
                new Airport { AirportCode = "DEL", Name = "Indira Gandhi International", City = "Delhi", Country = "India", Latitude = 28.5562, Longitude = 77.1000, TimeZone = "IST" },
                new Airport { AirportCode = "BKK", Name = "Suvarnabhumi Airport", City = "Bangkok", Country = "Thailand", Latitude = 13.6900, Longitude = 100.7501, TimeZone = "ICT" },
                new Airport { AirportCode = "SIN", Name = "Changi Airport", City = "Singapore", Country = "Singapore", Latitude = 1.3644, Longitude = 103.9915, TimeZone = "SGT" },
                new Airport { AirportCode = "JFK", Name = "John F. Kennedy", City = "New York", Country = "USA", Latitude = 40.6413, Longitude = -73.7781, TimeZone = "EST" }
            };

            await _context.Airports.AddRangeAsync(airports);
            await _context.SaveChangesAsync();
        }

        private async Task SeedAircraftsAsync()
        {
            if (await _context.Aircrafts.AnyAsync()) return;

            var aircrafts = new List<Aircraft>
            {
                new Aircraft { Registration = "A9C-TA", Type = "Boeing 787-9", Status = "Active" },
                new Aircraft { Registration = "A9C-TB", Type = "Boeing 787-9", Status = "Active" },
                new Aircraft { Registration = "A9C-TC", Type = "Boeing 787-9", Status = "Active" },
                new Aircraft { Registration = "A9C-DC", Type = "Airbus A321neo", Status = "Active" },
                new Aircraft { Registration = "A9C-DD", Type = "Airbus A321neo", Status = "Active" },
                new Aircraft { Registration = "A9C-XA", Type = "Airbus A320neo", Status = "Active" },
                new Aircraft { Registration = "A9C-XB", Type = "Airbus A320neo", Status = "Active" }
            };

            await _context.Aircrafts.AddRangeAsync(aircrafts);
            await _context.SaveChangesAsync();
        }
        private async Task SeedUsersAsync()
        {
            if (await _context.Users.AnyAsync()) return;

            var users = new List<User>
            {
                new User { Username = "admin", Password = "admin123", Role = "Admin" },
                new User { Username = "demo", Password = "demo123", Role = "User" }
            };

            await _context.Users.AddRangeAsync(users);
            await _context.SaveChangesAsync();
        }
    }
}
