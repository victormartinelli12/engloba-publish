namespace EnglobaSystem.Api.Application.DTOs.Response;

public record UserResponse(
    int ReadId,
    string Email,
    string Role,
    string AccessLevel,
    MemberResponse member
);