namespace OpsApi.Models;

public class DashboardSummaryDto
{
    public int TotalFlights { get; set; }
    public int DelayedFlights { get; set; }
    public int CancelledFlights { get; set; }
    public double OnTimePercentage { get; set; }
}

public class RouteStatsDto
{
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public int FlightsCount { get; set; }
}

public class DisruptionTypeStatsDto
{
    public string EventType { get; set; } = default!;
    public int Count { get; set; }
}

public class RecentAlertDto
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public DateTime EventUtc { get; set; }
    public int? MinutesDelta { get; set; }
    public string? Reason { get; set; }
}

public class ActiveDisruptionDto
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; } = default!;
    public string Origin { get; set; } = default!;
    public string Destination { get; set; } = default!;
    public string LastEventType { get; set; } = default!;
    public DateTime LastEventUtc { get; set; }
}

public class LiveFlightDto
{
    public string Icao24 { get; set; }
    public string Callsign { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double Altitude { get; set; }
    public double Velocity { get; set; }
}
