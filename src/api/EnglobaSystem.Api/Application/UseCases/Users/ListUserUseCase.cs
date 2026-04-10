using EnglobaSystem.Api.Application.DTOs.Request;
using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Users;

public sealed class ListUsersUseCase(IUnitOfWork uow)
{
    public async Task<IEnumerable<UserResponse>> ExecuteAsync(ListUsersRequest request)
    {
        int skip = request.Skip < 0 ? 0 : request.Skip;
        int take = request.Take > 50 ? 50 : request.Take;

        var users = await uow.Users.GetUsersAsync(skip, take);

        return users.Select(user => user.ToResponse());
    }
}