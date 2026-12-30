using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data.Configurations;

public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.StartedAt).HasDefaultValueSql("now()");
        builder.Property(t => t.DistanceKm).HasPrecision(10, 2);
        builder.Property(t => t.Score).HasPrecision(5, 2);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(t => t.DriverId, "IX_Trips_DriverId");
        builder.HasIndex(t => t.DriverId, "IX_Trips_DriverId_InProgress")
       .IsUnique()
       .HasFilter("\"Status\" = 'InProgress'");
        builder.HasOne(t => t.Driver)
               .WithMany(u => u.Trips)
               .HasForeignKey(t => t.DriverId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Vehicle)
               .WithMany(v => v.Trips)
               .HasForeignKey(t => t.VehicleId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}