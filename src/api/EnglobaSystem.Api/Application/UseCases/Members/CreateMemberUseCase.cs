using EnglobaSystem.Api.Application.DTOs.Request;
using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;

namespace EnglobaSystem.Api.Application.UseCases.Members;

public sealed class CreateMemberUseCase(IUnitOfWork uow)
{
    public async Task ExecuteAsync(CreateMemberRequest request)
    {
        var member = Member.Factory.Create(
            request.FirstName,
            request.LastName,
            request.Degree,
            request.PhoneNumber,
            request.Document,
            request.BirthDate);

        await uow.Members.CreateMemberAsync(member);
        await uow.CommitAsync();
    }
}