using EnglobaSystem.Api.Application.DTOs.Request;
using EnglobaSystem.Api.Application.UseCases.Members;
using Microsoft.AspNetCore.Mvc;

namespace EnglobaSystem.Api.Web.Endpoints;

public static class MemberEndpoints
{
    public static void MapMemberEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/members")
            .WithTags("Members");

        group.MapPost("/", async (
            [FromBody] CreateMemberRequest request,
            [FromServices] CreateMemberUseCase useCase) =>
        {
            await useCase.ExecuteAsync(request);
            return Results.Created();
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            [FromServices] GetMemberByIdUseCase useCase) =>
        {
            var response = await useCase.ExecuteAsync(id);
            return response is not null ? Results.Ok(response) : Results.NotFound();
        });

        group.MapGet("/birthdays/{month:int}", async (
            int month,
            [FromServices] GetBirthdaysOfMonthUseCase useCase) =>
        {
            var response = await useCase.ExecuteAsync(month);
            return Results.Ok(response);
        });
    }
}