using API.Application.Interfaces;
using API.Infrastructure.Persistence;
using API.Infrastructure.Persistence.Repositories;
using API.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace API.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext - InMemory database
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("TaskManagementDb"));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // HTTP Context Accessor
        services.AddHttpContextAccessor();

        return services;
    }
}
