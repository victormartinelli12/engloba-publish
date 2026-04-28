using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Repositories;

public sealed class MemberRepository(AppDbContex db) : Repository<Member>(db), IMemberRepository
{
    public async Task<Member?> FindMemberByIdAsync(Guid id)
    {
        return await GetById(id);
    }

    public async Task<IQueryable<Member>> GetBirthsOfMonthAsync(int month)
    {
        return await Task.FromResult(DbSet
            .AsNoTracking()
            .Where(m => m.BirthDate.Month == month));
    }

    public async Task CreateMemberAsync(Member member)
    {
        await CreateAsync(member);
    }

    public async Task<IQueryable<Member>> GetAvailableMembersAsync()
    {
        // Pegamos primeiro os IDs de quem já é usuário
        var userMemberIds = db.Users.Select(u => u.MemberId);

        // Retornamos apenas os membros que NÃO estão nessa lista de IDs
        return await Task.FromResult(DbSet
            .AsNoTracking()
            .Where(m => !userMemberIds.Contains(m.Id)));
    }
}