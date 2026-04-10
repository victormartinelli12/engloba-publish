namespace EnglobaSystem.Api.Application.DTOs.Request;

public record UpdatePasswordRequest(Guid UserId, string NewPassword);