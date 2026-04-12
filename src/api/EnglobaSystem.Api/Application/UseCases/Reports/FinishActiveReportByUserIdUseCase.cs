using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Reports;

public sealed class FinishActiveReportByUserIdUseCase(IUnitOfWork uow)
{
    public async Task<Report> ExecuteAsync(Guid userId)
    {
        var activeReport = await uow.Reports.FindActiveByUserIdAsync(userId);

        if (activeReport is null)
        {
            throw new AppException("No active report found", new Error(
                "ACTIVE_REPORT_NOT_FOUND", "This user does not have an active report to finish."
            ));
        }

        activeReport.Finish();
        await uow.CommitAsync();

        return activeReport;
    }
}