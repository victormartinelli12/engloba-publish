using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Out;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Application.UseCases.Reports;

public sealed class GetReportsOfMonthUseCase(IUnitOfWork uow)
{
    public async Task<IEnumerable<ReportResponse>> ExecuteAsync(int month, int year)
    {
        var query = await uow.Reports.GetReportsOfMonth(month, year);
        
        var reports = await query.ToListAsync();
        
        return reports.Select(r => r.ToResponse());
    }
}