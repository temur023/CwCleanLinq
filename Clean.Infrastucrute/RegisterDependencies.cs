using Clean.Applicationn.Abstractions;
using Clean.Applicationn.Services;
using Clean.Infrastructuree.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Clean.Infrastructuree;

public static class RegisterDependencies
{
    public static IServiceCollection RegisterInfrasctructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<ITaskAssignmentService, TaskAssignService>();
        services.AddScoped<IProjectService, ProjectService>();
        var connectionString = configuration.GetConnectionString("Default");
        services.AddDbContext<IDbContext,DataContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}