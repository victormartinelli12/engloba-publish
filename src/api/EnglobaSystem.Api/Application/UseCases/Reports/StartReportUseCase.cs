using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Reports;

public sealed class StartReportUseCase(IUnitOfWork uow)
{
    public async Task<ReportResponse> ExecuteAsync(Guid userId)
    {        
        var report = Report.Factory.Create(userId);

        await uow.Reports.CreateReport(report);
        await uow.CommitAsync();

        var newReport = await uow.Reports.FindReportByIdAsync(report.Id);

        return newReport!.ToResponse();
    }
}