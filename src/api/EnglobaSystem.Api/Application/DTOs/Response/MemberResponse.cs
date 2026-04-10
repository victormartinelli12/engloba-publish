namespace EnglobaSystem.Api.Application.DTOs.Response;

public record MemberResponse(
    int ReadId,
    string FullName,
    string Degree,
    DateTime BirthDate
);