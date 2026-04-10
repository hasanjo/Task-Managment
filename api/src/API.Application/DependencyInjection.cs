using API.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace API.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, Services.AuthService>();
        services.AddScoped<IUserService, Services.UserService>();
        services.AddScoped<ITaskService, Services.TaskService>();

        return services;
    }
}
