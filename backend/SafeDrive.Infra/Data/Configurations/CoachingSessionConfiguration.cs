using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data.Configurations;

public class CoachingSessionConfiguration : IEntityTypeConfiguration<CoachingSession>
{
    public void Configure(EntityTypeBuilder<CoachingSession> builder)
    {
        builder.HasKey(cs => cs.Id);
        builder.Property(cs => cs.Topic).HasMaxLength(200).IsRequired();
        builder.Property(cs => cs.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(cs => cs.Notes).HasMaxLength(1000);

        builder.HasOne(cs => cs.Driver)
               .WithMany(u => u.DriverCoachingSessions)
               .HasForeignKey(cs => cs.DriverId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Manager)
               .WithMany(u => u.ManagedCoachingSessions)
               .HasForeignKey(cs => cs.ManagerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}