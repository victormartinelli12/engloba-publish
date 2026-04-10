using EnglobaSystem.Api.Application.DTOs.Request;
using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Users;

public sealed class UpdateAccessLevelUseCase(IUnitOfWork uow)
{
    public async Task ExecuteAsync(UpdateAccessLevelRequest request)
    {
        var user = await uow.Users.FindUserByIdAsync(request.UserId);

        if (user is null)
        {
            throw new AppException("User not found", new Error(
                "USER_NOT_FOUND", "The specified user does not exist."
            ));
        }

        user.UpdateAccessLevel(request.NewLevel);

        await uow.CommitAsync();
    }
}