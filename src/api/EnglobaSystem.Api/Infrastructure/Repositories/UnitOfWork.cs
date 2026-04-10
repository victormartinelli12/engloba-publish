using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;

namespace EnglobaSystem.Api.Infrastructure.Repositories;

public class UnitOfWork(AppDbContex db) : IUnitOfWork
{
    private IMemberRepository? _memberRepository;
    private IUserRepository? _userRepository;
    private IReportRepository? _reportRepository;

    public IMemberRepository Members => _memberRepository ??= new MemberRepository(db);
    public IUserRepository Users => _userRepository ??= new UserRepository(db);
    public IReportRepository Reports => _reportRepository ??= new ReportRepository(db);

    public async Task CommitAsync()
    {
        await db.SaveChangesAsync();
    }

    public void Dispose()
    {
        db.Dispose();
        GC.SuppressFinalize(this);
    }
}