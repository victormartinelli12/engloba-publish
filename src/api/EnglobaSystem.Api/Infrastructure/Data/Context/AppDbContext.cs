using EnglobaSystem.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Data.Context;

public class AppDbContex(DbContextOptions<AppDbContex> options) : DbContext(options)
{
    public DbSet<Member> Members { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Report> Reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContex).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}