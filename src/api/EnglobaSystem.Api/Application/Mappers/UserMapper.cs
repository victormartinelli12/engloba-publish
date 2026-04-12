using EnglobaSystem.Api.Application.DTOs.Response;
using EnglobaSystem.Api.Domain.Entities;

namespace EnglobaSystem.Api.Application.Mappers;

public static class UserMapper
{
    public static UserResponse ToResponse(this User user)
    {
        return new UserResponse(
            user.Id,
            user.ReadId,
            user.Email,
            user.Role.ToString(),
            user.AccessLevel.ToString(),
            user.Member!.ToResponse()
        );
    }
}