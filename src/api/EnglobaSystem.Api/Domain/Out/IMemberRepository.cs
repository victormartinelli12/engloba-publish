using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Domain.Out;

public interface IMemberRepository
{
    Task<Member?> FindMemberByIdAsync(Guid id);
    Task<IQueryable<Member>> GetBirthsOfMonthAsync(int month);
    Task CreateMemberAsync(Member member);
    Task<IQueryable<Member>> GetAvailableMembersAsync();
}