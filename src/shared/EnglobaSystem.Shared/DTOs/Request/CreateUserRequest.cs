using EnglobaSystem.Shared.Enums;

namespace EnglobaSystem.Shared.DTOs.Request;

public record CreateUserRequest(
    Guid MemberId, 
    string Email, 
    string Password, 
    EMemberRole Role
);