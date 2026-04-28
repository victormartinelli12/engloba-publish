using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Application.Mappers;

public static class MemberMapper
{
    public static MemberResponse ToResponse(this Member member)
    {
        return new MemberResponse(
            member.Id, 
            member.ReadId,
            $"{member.FirstName} {member.LastName}",
            member.Degree.ToString(),
            member.BirthDate
        );
    }
}