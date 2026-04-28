namespace EnglobaSystem.Shared.DTOs.Response;

public record MemberResponse(
    Guid Id,
    int ReadId,
    string FullName,
    string Degree,
    DateTime BirthDate
);