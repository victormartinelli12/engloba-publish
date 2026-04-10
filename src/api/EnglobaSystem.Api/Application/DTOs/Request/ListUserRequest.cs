namespace EnglobaSystem.Api.Application.DTOs.Request;

public record ListUsersRequest(int Skip = 0, int Take = 50);