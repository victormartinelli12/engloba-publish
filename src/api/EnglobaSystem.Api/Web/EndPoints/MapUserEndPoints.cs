using EnglobaSystem.Api.Application.DTOs.Request;
using EnglobaSystem.Api.Application.UseCases.Users;
using Microsoft.AspNetCore.Mvc;

namespace EnglobaSystem.Api.Web.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users")
            .WithTags("Users");

        group.MapPost("/", async (
            [FromBody] CreateUserRequest request,
            [FromServices] CreateUserUseCase useCase) =>
        {
            await useCase.ExecuteAsync(request);
            return Results.Created(); 
        });

        group.MapGet("/", async (
            [FromQuery] int skip,
            [FromQuery] int take,
            [FromServices] ListUsersUseCase useCase) =>
        {
            var request = new ListUsersRequest(skip, take);
            var response = await useCase.ExecuteAsync(request);
            return Results.Ok(response);
        });

        group.MapPatch("/access-level", async (
            [FromBody] UpdateAccessLevelRequest request,
            [FromServices] UpdateAccessLevelUseCase useCase) =>
        {
            await useCase.ExecuteAsync(request);
            return Results.NoContent(); 
        });

        group.MapPatch("/password", async (
            [FromBody] UpdatePasswordRequest request,
            [FromServices] UpdatePasswordUseCase useCase) =>
        {
            await useCase.ExecuteAsync(request);
            return Results.NoContent();
        });
    }
}