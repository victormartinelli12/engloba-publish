namespace EnglobaSystem.Shared.DTOs.Request;

public record UpdatePasswordRequest(Guid UserId, string NewPassword);