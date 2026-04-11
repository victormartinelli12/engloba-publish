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
        // Se TotalTime for nulo, retorna "00:00" ou uma string vazia
        report.TotalTime?.ToString(@"hh\:mm") ?? "00:00",
        // Se ReportStatus for nulo, retorna "Em aberto"
        report.ReportStatus?.ToString() ?? "Em aberto",
        report.User?.ToResponse()
    );
}
}