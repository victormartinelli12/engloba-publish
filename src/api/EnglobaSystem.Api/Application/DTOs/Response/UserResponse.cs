namespace EnglobaSystem.Api.Application.DTOs.Response;

public record UserResponse(
    Guid Id,
    int ReadId,
    string Email,
    string Role,
    string AccessLevel,
    MemberResponse member
);