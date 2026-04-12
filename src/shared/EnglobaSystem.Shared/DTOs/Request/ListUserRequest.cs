namespace EnglobaSystem.Shared.DTOs.Request;

public record ListUsersRequest(int Skip = 0, int Take = 50);