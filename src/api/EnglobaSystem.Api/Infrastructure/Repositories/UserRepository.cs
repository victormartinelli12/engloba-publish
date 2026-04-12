using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Enums;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Repositories;

public sealed class UserRepository(AppDbContex db) : Repository<User>(db), IUserRepository
{
    public async Task<User?> FindUserByIdAsync(Guid id)
    {
        return await db.Users
            .Include(u => u.Member)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetUsersAsync(int skip, int take)
    {
        return await DbSet
            .AsNoTracking()
            .Include(u => u.Member)
            .OrderBy(u => u.CreatedAt)
            .Where(x => x.Member!.Status == EMemberStatus.Active)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task CreateUser(User user)
    {
        await CreateAsync(user);
    }

    public async Task<User?> FindByEmailAsync(string email)
    {
        return await DbSet
            .Include(x => x.Member)
            .FirstOrDefaultAsync(x => x.Email == email);
    }
}