using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data.Configurations;

public class CoachingSessionEventConfiguration : IEntityTypeConfiguration<CoachingSessionEvent>
{
    public void Configure(EntityTypeBuilder<CoachingSessionEvent> builder)
    {
        builder.HasKey(cse => cse.Id);
        builder.HasIndex(cse => new { cse.CoachingSessionId, cse.DrivingEventId }).IsUnique();

        builder.HasOne(cse => cse.CoachingSession)
               .WithMany(cs => cs.CoachingSessionEvents)
               .HasForeignKey(cse => cse.CoachingSessionId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cse => cse.DrivingEvent)
               .WithMany(e => e.CoachingSessionEvents)
               .HasForeignKey(cse => cse.DrivingEventId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}