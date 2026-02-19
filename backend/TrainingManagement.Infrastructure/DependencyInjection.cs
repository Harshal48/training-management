using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrainingManagement.Application.Abstractions;
using TrainingManagement.Infrastructure.Data;
using TrainingManagement.Infrastructure.Repositories;
using TrainingManagement.Infrastructure.Security;

namespace TrainingManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var provider = (config["Database:Provider"] ?? "Sqlite").Trim();
        var connectionString = config.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Missing connection string: ConnectionStrings:DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlServer(connectionString);
                return;
            }

            options.UseSqlite(connectionString);
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITrainingRepository, TrainingRepository>();
        services.AddScoped<IUserTrainingRepository, UserTrainingRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();

        services.AddScoped<DbSeeder>();

        return services;
    }
}

