using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rohpaymo.Core.Entities;

namespace Rohpaymo.Infrastructure.Configurations;

public class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.ToTable("Routes");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Number).IsRequired().HasMaxLength(20);
        builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Description).HasMaxLength(500);
        builder.Property(r => r.Geometry).HasColumnType("geometry(LineString, 4326)");

        builder.HasIndex(r => r.Number).IsUnique();
        builder.HasIndex(r => r.IsActive);
    }
}

public class StopConfiguration : IEntityTypeConfiguration<Stop>
{
    public void Configure(EntityTypeBuilder<Stop> builder)
    {
        builder.ToTable("Stops");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Address).HasMaxLength(300);
        builder.Property(s => s.Location).HasColumnType("geometry(Point, 4326)").IsRequired();
        builder.Property(s => s.QRCode).HasMaxLength(500);

        builder.HasIndex(s => s.Location).HasMethod("GIST");
    }
}

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Number).IsRequired().HasMaxLength(20);
        builder.Property(v => v.Model).HasMaxLength(100);

        builder.HasIndex(v => v.Number).IsUnique();
        builder.HasIndex(v => v.Status);

        builder.HasOne(v => v.Route)
            .WithMany(r => r.Vehicles)
            .HasForeignKey(v => v.RouteId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(v => v.Driver)
            .WithMany(d => d.Vehicles)
            .HasForeignKey(v => v.DriverId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Drivers");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(d => d.LastName).IsRequired().HasMaxLength(100);
        builder.Property(d => d.PhoneNumber).IsRequired().HasMaxLength(20);
        builder.Property(d => d.LicenseNumber).HasMaxLength(50);

        builder.HasIndex(d => d.UserId).IsUnique();

        builder.HasOne(d => d.User)
            .WithOne(u => u.Driver)
            .HasForeignKey<Driver>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class TrackingHistoryConfiguration : IEntityTypeConfiguration<TrackingHistory>
{
    public void Configure(EntityTypeBuilder<TrackingHistory> builder)
    {
        builder.ToTable("TrackingHistories");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Location).HasColumnType("geometry(Point, 4326)").IsRequired();
        builder.Property(t => t.Timestamp).IsRequired();

        builder.HasIndex(t => t.VehicleId);
        builder.HasIndex(t => t.Timestamp);
        builder.HasIndex(t => t.Location).HasMethod("GIST");

        builder.HasOne(t => t.Vehicle)
            .WithMany(v => v.TrackingHistories)
            .HasForeignKey(t => t.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class RouteStopConfiguration : IEntityTypeConfiguration<RouteStop>
{
    public void Configure(EntityTypeBuilder<RouteStop> builder)
    {
        builder.ToTable("RouteStops");
        builder.HasKey(rs => new { rs.RouteId, rs.StopId });

        builder.HasIndex(rs => new { rs.RouteId, rs.Order }).IsUnique();

        builder.HasOne(rs => rs.Route)
            .WithMany(r => r.RouteStops)
            .HasForeignKey(rs => rs.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rs => rs.Stop)
            .WithMany(s => s.RouteStops)
            .HasForeignKey(rs => rs.StopId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
{
    public void Configure(EntityTypeBuilder<Shift> builder)
    {
        builder.ToTable("Shifts");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.StartTime).IsRequired();

        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => new { s.VehicleId, s.Status });

        builder.HasOne(s => s.Vehicle)
            .WithMany(v => v.Shifts)
            .HasForeignKey(s => s.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Driver)
            .WithMany(d => d.Shifts)
            .HasForeignKey(s => s.DriverId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Route)
            .WithMany()
            .HasForeignKey(s => s.RouteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
