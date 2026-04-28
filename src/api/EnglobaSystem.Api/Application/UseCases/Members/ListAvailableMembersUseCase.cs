using EnglobaSystem.Api.Application.Mappers;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Shared.DTOs.Response; // Este deve ser o ÚNICO MemberResponse
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Application.UseCases.Members;

public sealed class ListAvailableMembersUseCase(IUnitOfWork uow)
{
    public async Task<List<EnglobaSystem.Api.Application.DTOs.Response.MemberResponse>> ExecuteAsync()
    {
        var query = await uow.Members.GetAvailableMembersAsync();
        
        // Trazemos para a memória do servidor primeiro para evitar erro de tradução SQL
        var membersList = await query.ToListAsync();

        return membersList.Select(m => new EnglobaSystem.Api.Application.DTOs.Response.MemberResponse(
            m.Id,
            m.ReadId,
            $"{m.FirstName} {m.LastName}",
            m.Degree.ToString(),
            m.BirthDate
        )).ToList();
    }
}