namespace EnglobaSystem.Api.Domain.Out;

public interface IUnitOfWork : IDisposable
{
    IMemberRepository Members { get; }
    IUserRepository Users { get; }
    IReportRepository Reports { get; }
    Task CommitAsync();
}