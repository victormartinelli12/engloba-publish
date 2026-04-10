using EnglobaSystem.Api.Application.DTOs.Request;
using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Users;

public sealed class CreateUserUseCase(IUnitOfWork uow)
{
    public async Task ExecuteAsync(CreateUserRequest request)
    {
        var member = await uow.Members.FindMemberByIdAsync(request.MemberId);
        if (member is null)
        {
            throw new AppException("Member cannot be found", new Error(
                "MEMBER_NOT_FOUND", "Member cannot be found."
            ));
        }

        var user = User.Factory.Create(
            request.MemberId,
            request.Email,
            request.Password,
            request.Role);

        await uow.Users.CreateUser(user);
        await uow.CommitAsync();
    }
}