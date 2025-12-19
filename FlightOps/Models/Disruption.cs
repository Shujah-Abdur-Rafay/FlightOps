using System;
using System.Collections.Generic;

namespace FlightOps.Models;

public partial class Disruption
{
    public int DisruptionId { get; set; }

    public int FlightId { get; set; } 
    public string Type { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string Description { get; set; } = null!;

    public DateTime ReportedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }

    public virtual Flight Flight { get; set; } = null!;
}
