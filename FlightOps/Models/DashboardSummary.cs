namespace OpsApi.Models;

public class DashboardSummary
{
    public int TotalFlights { get; set; }
    public int OnTimeFlights { get; set; }
    public int DelayedFlights { get; set; }
    public int CancelledFlights { get; set; }

    // Calculated property
    public double OnTimePercentage =>
        TotalFlights == 0 ? 0 : Math.Round((double)OnTimeFlights / TotalFlights * 100, 1);
}