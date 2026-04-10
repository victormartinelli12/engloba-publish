using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Application.Mappers;

public static class ReportMapper
{
    public static ReportResponse ToResponse(this Report report)
    {
        return new ReportResponse(
            report.ReadId,
            report.StartTime,
            report.EndTime,
            report.TotalTime.ToString(@"hh\:mm"),
            report.ReportStatus.ToString(),
            report.User?.ToResponse()
        );
    }
}