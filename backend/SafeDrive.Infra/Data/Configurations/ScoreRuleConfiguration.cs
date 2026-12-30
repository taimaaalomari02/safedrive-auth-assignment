using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data.Configurations;

public class ScoreRuleConfiguration : IEntityTypeConfiguration<ScoreRule>
{
    public void Configure(EntityTypeBuilder<ScoreRule> builder)
    {
        builder.HasKey(sr => sr.Id);
        builder.HasIndex(sr => sr.EventType).IsUnique();
        builder.Property(sr => sr.EventType).HasConversion<string>().HasMaxLength(30);
    }
}