using GitServerApplication.Repositories;
using GitServerInfrastructure.Data;
using GitServerInfrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GitServerInfrastructure;

/// <summary>Registers infrastructure services.</summary>
public static class DependencyInjection
{
    private const string DatabaseConnectionStringName = "GitServerDb";

    /// <summary>Registers database and repository services.</summary>
    /// <exception cref="InvalidOperationException">The PostgreSQL connection string is missing.</exception>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(DatabaseConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{DatabaseConnectionStringName}' is required.");
        }

        services.AddDbContext<GitServerDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IAssignmentRepository, AssignmentRepository>();

        return services;
    }
}
