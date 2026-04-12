using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Repositories;

public sealed class ReportRepository(AppDbContex db) : Repository<Report>(db), IReportRepository
{
    public async Task CreateReport(Report report)
    {
        await CreateAsync(report);
    }

    public async Task<Report?> FindReportByIdAsync(Guid id)
    {
        return await DbSet
            .Include(x => x.User)
                .ThenInclude(x => x.Member)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<IQueryable<Report>> GetReportsOfMonth(int month, int year)
    {
        return await Task.FromResult(DbSet
            .AsNoTracking()
            .Include(r => r.User)
                .ThenInclude(u => u!.Member)
            .Where(r => r.StartTime.Month == month && r.StartTime.Year == year)
            .OrderByDescending(r => r.StartTime));
    }

    public async Task<Report?> FindActiveByUserIdAsync(Guid userId)
    {
    return await DbSet
        .FirstOrDefaultAsync(r => r.UserId == userId && r.EndTime == null);
    }
}