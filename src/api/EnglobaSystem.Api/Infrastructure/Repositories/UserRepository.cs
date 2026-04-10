using EnglobaSystem.Api.Domain.Entities;
using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Repositories;

public sealed class UserRepository(AppDbContex db) : Repository<User>(db), IUserRepository
{
    public async Task<User?> FindUserByIdAsync(Guid id)
    {
        return await DbSet
            .Include(u => u.Member)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetUsersAsync(int skip, int take)
    {
        return await DbSet
            .AsNoTracking()
            .Include(u => u.Member)
            .OrderBy(u => u.Email)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
    }

    public async Task CreateUser(User user)
    {
        await CreateAsync(user);
    }
}