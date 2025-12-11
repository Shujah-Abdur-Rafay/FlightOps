using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Context
{
    public partial class FlightOpsDbContext
    {
        public virtual DbSet<FlightTelemetry> FlightTelemetries { get; set; } = null!;
    }
}
