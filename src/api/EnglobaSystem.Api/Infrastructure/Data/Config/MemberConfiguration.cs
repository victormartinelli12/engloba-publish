using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglobaSystem.Api.Infrastructure.Data.Config;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.ReadId).ValueGeneratedOnAdd();

        builder.Property(m => m.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.LastName).HasMaxLength(100).IsRequired();
        builder.Property(m => m.Document).HasMaxLength(11).IsRequired();
        builder.HasIndex(m => m.Document).IsUnique();

        builder.Property(m => m.Degree)
            .HasConversion(v => v.ToString(), v => (EDegree)Enum.Parse(typeof(EDegree), v));

        builder.Property(m => m.Status)
            .HasConversion(v => v.ToString(), v => (EMemberStatus)Enum.Parse(typeof(EMemberStatus), v));
    }
}