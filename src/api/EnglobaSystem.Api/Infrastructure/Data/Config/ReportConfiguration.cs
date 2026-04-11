using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglobaSystem.Api.Infrastructure.Data.Config;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
{
    builder.ToTable("Reports");
    builder.HasKey(r => r.Id);

    builder.Property(r => r.ReadId).ValueGeneratedOnAdd();
    
    builder.Property(r => r.StartTime).IsRequired();
    builder.Property(r => r.EndTime); // Já é opcional por padrão se for DateTime?

    // ALTERAÇÃO AQUI: Remova o IsRequired()
    builder.Property(r => r.TotalTime)
        .HasColumnType("interval")
        .IsRequired(false); // Agora permite NULL no banco

    // ALTERAÇÃO AQUI: Remova o IsRequired() e trate a conversão para nulo
    builder.Property(r => r.ReportStatus)
        .HasConversion(
            v => v.ToString(), 
            v => string.IsNullOrEmpty(v) ? (EReportStatus?)null : (EReportStatus)Enum.Parse(typeof(EReportStatus), v))
        .IsRequired(false); // Agora permite NULL no banco

    builder.HasOne(r => r.User)
        .WithMany()
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.Restrict); 
}
}