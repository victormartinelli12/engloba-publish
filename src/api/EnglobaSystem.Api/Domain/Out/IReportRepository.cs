using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Domain.Out;

public interface IReportRepository
{
    Task CreateReport(Report report);
    Task<IQueryable<Report>> GetReportsOfMonth(int month, int year);
    Task<Report?> FindReportByIdAsync(Guid id);
    Task<Report?> FindActiveByUserIdAsync(Guid userId);
}