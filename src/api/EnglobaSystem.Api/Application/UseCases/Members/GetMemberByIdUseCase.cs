using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Members;

public sealed class GetMemberByIdUseCase(IUnitOfWork uow)
{
    public async Task<MemberResponse?> ExecuteAsync(Guid id)
    {
        Member? member = await uow.Members.FindMemberByIdAsync(id);
        return member!.ToResponse();
    }
}