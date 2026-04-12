using EnglobaSystem.Api.Application.Exceptions;
using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Members;

public sealed class InactivateMemberUseCase(IUnitOfWork uow)
{
    public async Task ExecuteAsync(Guid userId) // Vamos tratar como userId
    {
        // Em vez de buscar direto por membro, buscamos o usuário que contém o membro
        var user = await uow.Users.FindUserByIdAsync(userId);

        if (user is null || user.Member is null)
        {
            throw new AppException("Member not found", new Error(
                "MEMBER_NOT_FOUND", "Member not found for this user."
            ));
        }

        // Agora sim, inativamos o membro vinculado a esse usuário
        user.Member.UpdateStatus();

        await uow.CommitAsync();
    }
}