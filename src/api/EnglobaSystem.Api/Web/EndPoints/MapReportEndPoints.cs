using EnglobaSystem.Api.Application.UseCases.Reports;
using Microsoft.AspNetCore.Mvc;

namespace EnglobaSystem.Api.Web.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/reports")
            .WithTags("Reports");

        group.MapPost("/start/{userId:guid}", async (
            Guid userId,
            [FromServices] StartReportUseCase useCase) =>
        {
            var response = await useCase.ExecuteAsync(userId);
            return Results.Created($"/reports/{response.User!.ReadId}", response);
        });

        group.MapPatch("/finish/{reportId:guid}", async (
            Guid reportId,
            [FromServices] FinishReportUseCase useCase) =>
        {
            var response = await useCase.ExecuteAsync(reportId);
            return Results.Ok(response);
        });

        group.MapPatch("/finish-active/{userId:guid}", async (
            Guid userId,
            [FromServices] FinishActiveReportByUserIdUseCase useCase) =>
        {
            var response = await useCase.ExecuteAsync(userId);
            return Results.Ok(response);
        });

        group.MapGet("/monthly", async (
            [FromQuery] int month,
            [FromQuery] int year,
            [FromServices] GetReportsOfMonthUseCase useCase) =>
        {
            var response = await useCase.ExecuteAsync(month, year);
            return Results.Ok(response);
        });
    }
}