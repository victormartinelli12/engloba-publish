using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Domain.Out;

public interface IUserRepository
{
    Task<User?> FindUserByIdAsync(Guid id);
    Task<IEnumerable<User>> GetUsersAsync(int skip, int take);
    Task CreateUser(User user);
    Task<User?> FindByEmailAsync(string email);
}