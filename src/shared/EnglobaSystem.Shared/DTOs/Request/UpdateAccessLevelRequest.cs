using EnglobaSystem.Shared.Enums;

namespace EnglobaSystem.Shared.DTOs.Request;

public record UpdateAccessLevelRequest(
    Guid UserId, EAccessLevel NewLevel
);