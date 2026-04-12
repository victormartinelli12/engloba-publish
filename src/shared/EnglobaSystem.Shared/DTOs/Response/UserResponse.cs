namespace EnglobaSystem.Shared.DTOs.Response;

public record UserResponse(
    Guid Id, 
    int ReadId,
    string Email,
    string Role,
    string AccessLevel,
    MemberResponse Member
);