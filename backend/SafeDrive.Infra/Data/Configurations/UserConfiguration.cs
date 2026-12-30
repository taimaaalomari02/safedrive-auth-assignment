using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
        builder.Property(u => u.FullName).HasMaxLength(150).IsRequired();
        
        builder.Property(u => u.PhoneNumber).HasMaxLength(30).IsRequired();
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.PhotoUrl).HasMaxLength(500);
        builder.Property(u => u.LicenceNumber).HasMaxLength(50);
        builder.Property(u => u.CurrentScore).HasPrecision(5, 2);
        builder.Property(u => u.RiskLevel).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(u => u.Role)
               .WithMany(r => r.Users)
               .HasForeignKey(u => u.RoleId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}