using EnglobaSystem.Api.Domain.Abstractions;
using EnglobaSystem.Api.Domain.Enums;

namespace EnglobaSystem.Api.Domain.Entities;

public sealed class Report : Entity
{
    public Guid UserId { get; private set; }
    public User? User { get; private set; }
    public DateTime StartTime { get; private set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; private set; }
    public TimeSpan? TotalTime { get; private set; }
    public EReportStatus? ReportStatus { get; private set; } 

    public static class Factory
    {
        public static Report Create(Guid userId)
        {
            return new Report
            {
                UserId = userId
            };
        }
    }

    public void Finish()
    {
        if (EndTime is not null)
        {
            throw new DomainException("Report already finished", new Error(
                "REPORT_ALREADY_FINISHED", "Report already finished"
            ));
        }

        EndTime = DateTime.UtcNow;
        TotalTime = EndTime.Value - StartTime;
        
        ReportStatus = TotalTime >= TimeSpan.FromHours(1)
            ? EReportStatus.Completed
            : EReportStatus.Incompleted;

        SetUpdatedAt();
    }
}