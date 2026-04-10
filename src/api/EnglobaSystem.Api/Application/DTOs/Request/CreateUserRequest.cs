using EnglobaSystem.Api.Domain.Enums;

namespace EnglobaSystem.Api.Application.DTOs.Request;

public record CreateUserRequest(
    Guid MemberId, 
    string Email, 
    string Password, 
    EMemberRole Role
);