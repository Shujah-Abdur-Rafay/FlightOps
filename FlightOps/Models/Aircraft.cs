using System;
using System.Collections.Generic;

namespace FlightOps.Models;

public partial class Aircraft
{
    public int AircraftId { get; set; }

    public string? Registration { get; set; }

    public string? Type { get; set; }

    public int? Capacity { get; set; }

    public string? Status { get; set; }
}
