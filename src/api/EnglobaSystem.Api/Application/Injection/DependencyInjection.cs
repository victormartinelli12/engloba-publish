using EnglobaSystem.Api.Application.UseCases.Auth;
using EnglobaSystem.Api.Application.UseCases.Members;
using EnglobaSystem.Api.Application.UseCases.Reports;
using EnglobaSystem.Api.Application.UseCases.Users;

namespace EnglobaSystem.Api.Application.Injection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        
        services.AddScoped<CreateMemberUseCase>();
        services.AddScoped<GetMemberByIdUseCase>();
        services.AddScoped<GetBirthdaysOfMonthUseCase>();
        services.AddScoped<InactivateMemberUseCase>();
        services.AddScoped<ListAvailableMembersUseCase>();

        services.AddScoped<LoginUseCase>();
        
        services.AddScoped<CreateUserUseCase>();
        services.AddScoped<ListUsersUseCase>();
        services.AddScoped<UpdateAccessLevelUseCase>();
        services.AddScoped<UpdatePasswordUseCase>();

        services.AddScoped<FinishReportUseCase>();
        services.AddScoped<FinishActiveReportByUserIdUseCase>();
        services.AddScoped<GetReportsOfMonthUseCase>();
        services.AddScoped<StartReportUseCase>();
        
        return services;
    }
}