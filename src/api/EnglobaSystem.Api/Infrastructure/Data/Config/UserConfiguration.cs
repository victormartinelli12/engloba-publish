using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglobaSystem.Api.Infrastructure.Data.Config;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.ReadId).ValueGeneratedOnAdd();
        builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Password).IsRequired();

        // Conversão de Enums para String
        builder.Property(u => u.Role)
            .HasConversion(v => v.ToString(), v => (EMemberRole)Enum.Parse(typeof(EMemberRole), v))
            .IsRequired();

        builder.Property(u => u.AccessLevel)
            .HasConversion(v => v.ToString(), v => (EAccessLevel)Enum.Parse(typeof(EAccessLevel), v))
            .IsRequired();

        builder.HasOne(u => u.Member)
            .WithOne() 
            .HasForeignKey<User>(u => u.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}