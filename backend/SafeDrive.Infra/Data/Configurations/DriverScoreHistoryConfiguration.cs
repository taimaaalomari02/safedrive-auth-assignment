using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data.Configurations;

public class DriverScoreHistoryConfiguration : IEntityTypeConfiguration<DriverScoreHistory>
{
    public void Configure(EntityTypeBuilder<DriverScoreHistory> builder)
    {
        builder.HasKey(h => h.Id);
        builder.HasIndex(h => new { h.DriverId, h.Date }).IsUnique();
        builder.Property(h => h.Score).HasPrecision(5, 2);

        
        builder.HasOne(h => h.Driver)
               .WithMany(u => u.ScoreHistory)
               .HasForeignKey(h => h.DriverId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}