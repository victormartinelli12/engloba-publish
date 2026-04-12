using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Domain.Out;

public interface ITokenService
{
    string GenerateToken(User user);
}