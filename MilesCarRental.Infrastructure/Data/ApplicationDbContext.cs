using Microsoft.EntityFrameworkCore;
using MilesCarRental.Domain.Entities;

namespace MilesCarRental.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets
    public DbSet<Market> Markets { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<VehicleAvailability> VehicleAvailabilities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de Market
        modelBuilder.Entity<Market>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Code).IsUnique();
        });

        // Configuración de Location
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.ZipCode).HasMaxLength(20);
            entity.Property(e => e.Latitude).HasPrecision(10, 7);
            entity.Property(e => e.Longitude).HasPrecision(10, 7);

            entity.HasOne(e => e.Market)
                .WithMany(m => m.Locations)
                .HasForeignKey(e => e.MarketId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de Vehicle (FINAL)
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Brand).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PlateNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FuelType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TransmissionType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.PricePerDay).HasPrecision(10, 2);

            entity.HasIndex(e => e.PlateNumber).IsUnique();
        });

        // Configuración de VehicleAvailability (SIMPLIFICADO)
        modelBuilder.Entity<VehicleAvailability>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Vehicle)
                .WithMany(v => v.VehicleAvailabilities)
                .HasForeignKey(e => e.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Location)
                .WithMany(l => l.VehicleAvailabilities)
                .HasForeignKey(e => e.LocationId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.VehicleId, e.LocationId });
        });

      
    }
}