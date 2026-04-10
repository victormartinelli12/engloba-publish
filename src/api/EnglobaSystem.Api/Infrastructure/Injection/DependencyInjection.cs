using EnglobaSystem.Api.Domain.Out;
using EnglobaSystem.Api.Infrastructure.Data.Context;
using EnglobaSystem.Api.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EnglobaSystem.Api.Infrastructure.Injection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContex>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        
        return services;
    }
}