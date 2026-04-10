using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Reports;

public sealed class FinishReportUseCase(IUnitOfWork uow)
{
    public async Task<ReportResponse> ExecuteAsync(Guid reportId)
    {
        Report? report = await uow.Reports.FindReportByIdAsync(reportId);

        if (report is null)
            throw new AppException("Report not found", new Error(
                "REPORT_NOT_FOUND", "Report not found."
            ));

        report.Finish();

        await uow.CommitAsync();

        return report.ToResponse();
    }
}