using System.Text.Json.Serialization;

namespace EnglobaSystem.Shared.DTOs.Response;

public record MonthlyReportResponse
{
    [JsonPropertyName("memberName")]
    public string MemberName { get; init; } = string.Empty;

    [JsonPropertyName("totalHours")]
    public double TotalHours { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("dateDisplay")] // Mudamos para string para não bugar
    public string DateDisplay { get; init; } = string.Empty;

    public MonthlyReportResponse() { }

    public MonthlyReportResponse(string memberName, double totalHours, string status, string dateDisplay)
    {
        MemberName = memberName;
        TotalHours = totalHours;
        Status = status;
        DateDisplay = dateDisplay;
    }
}