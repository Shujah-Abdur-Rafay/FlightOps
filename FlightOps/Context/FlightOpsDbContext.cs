using System;
using System.Collections.Generic;
using FlightOps.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightOps.Context
{
    public partial class FlightOpsDbContext : DbContext
    {
        public FlightOpsDbContext()
        {
        }

        public FlightOpsDbContext(DbContextOptions<FlightOpsDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Aircraft> Aircrafts { get; set; }
        public virtual DbSet<Airport> Airports { get; set; }
        public virtual DbSet<Disruption> Disruptions { get; set; }
        public virtual DbSet<Flight> Flights { get; set; }

        // NEW fixed routes table
        public virtual DbSet<FixedRoute> FixedRoutes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect sensitive information, move the connection string to appsettings.json.
            => optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=FlightOpsDB;Trusted_Connection=True;TrustServerCertificate=True;"
            );

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------------------------
            // Aircraft
            // ---------------------------
            modelBuilder.Entity<Aircraft>(entity =>
            {
                entity.HasKey(e => e.AircraftId).HasName("PK_Aircrafts");

                entity.Property(e => e.Registration).HasMaxLength(20);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Type).HasMaxLength(50);
            });

            // ---------------------------
            // Airport
            // ---------------------------
            modelBuilder.Entity<Airport>(entity =>
            {
                entity.HasKey(e => e.AirportCode).HasName("PK_Airports");

                entity.Property(e => e.AirportCode).HasMaxLength(5);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.Name).HasMaxLength(100);
                entity.Property(e => e.TimeZone).HasMaxLength(50);
            });

            // ---------------------------
            // Disruption
            // ---------------------------
            modelBuilder.Entity<Disruption>(entity =>
            {
                entity.HasKey(e => e.DisruptionId).HasName("PK_Disruptions");

                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.ReportedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.ResolvedAt).HasColumnType("datetime");
                entity.Property(e => e.ResolvedBy).HasMaxLength(100);
                entity.Property(e => e.Severity).HasMaxLength(20);
                entity.Property(e => e.Type).HasMaxLength(50);

                entity.HasOne(d => d.Flight)
                    .WithMany(f => f.Disruptions)
                    .HasForeignKey(d => d.FlightId)
                    .HasConstraintName("FK_Disruptions_Flights");
            });

            // ---------------------------
            // Flight
            // ---------------------------
            modelBuilder.Entity<Flight>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_Flights");

                entity.Property(e => e.FlightNumber).HasMaxLength(10);
                entity.Property(e => e.DepartureAirport).HasMaxLength(5);
                entity.Property(e => e.ArrivalAirport).HasMaxLength(5);
                entity.Property(e => e.ScheduledDeparture).HasColumnType("datetime");
                entity.Property(e => e.ScheduledArrival).HasColumnType("datetime");
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Remarks).HasMaxLength(500);
            });

            // ---------------------------
            // FixedRoute (NEW entity)
            // ---------------------------
            modelBuilder.Entity<FixedRoute>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_FixedRoutes");

                entity.Property(e => e.FlightNumber)
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(e => e.Origin)
                    .HasMaxLength(5)
                    .IsRequired();

                entity.Property(e => e.Destination)
                    .HasMaxLength(5)
                    .IsRequired();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
