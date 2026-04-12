using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Shared.DTOs.Response;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Application.UseCases.Reports;

public sealed class GetReportsOfMonthUseCase(IUnitOfWork uow)
{
    public async Task<IEnumerable<MonthlyReportResponse>> ExecuteAsync(int month, int year)
    {
        var query = await uow.Reports.GetReportsOfMonth(month, year);
        var reports = await query.ToListAsync();
        
        return reports.Select(r => {
            var hours = r.TotalTime?.TotalHours ?? 0;
            
            // REGRA DE OURO: Se tem 1h ou mais, é COMPLETO.
            var calculatedStatus = hours >= 1.0 ? "Completed" : "Incompleted";

            return new MonthlyReportResponse(
                $"{r.User?.Member?.FirstName} {r.User?.Member?.LastName}".Trim(),
                hours,
                calculatedStatus,
                r.StartTime.ToString("dd/MM/yyyy HH:mm") // Enviamos a data já formatada
            );
        }).ToList();
    }
}