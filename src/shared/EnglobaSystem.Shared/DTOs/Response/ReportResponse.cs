namespace EnglobaSystem.Shared.DTOs.Response;

public record ReportResponse(
    int ReadId,
    DateTime StartTime,
    DateTime? EndTime,
    string TotalTime,
    string Status,
    UserResponse? User
);