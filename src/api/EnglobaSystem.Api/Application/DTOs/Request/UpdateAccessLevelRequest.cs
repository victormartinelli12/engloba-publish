using EnglobaSystem.Api.Domain.Enums;

namespace EnglobaSystem.Api.Application.DTOs.Request;

public record UpdateAccessLevelRequest(
    Guid UserId, EAccessLevel NewLevel
);