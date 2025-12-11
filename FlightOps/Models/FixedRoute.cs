using FlightOps.Models;

namespace FlightOps.Models;

public class FixedRoute
{
    public int Id { get; set; }
    public string FlightNumber { get; set; } = null!;
    public string Origin { get; set; } = null!;
    public string Destination { get; set; } = null!;
}
