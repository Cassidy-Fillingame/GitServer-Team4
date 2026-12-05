using GitServerDomain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GitServerInfrastructure.Data;

/// <summary>Represents the application's PostgreSQL database context.</summary>
public sealed class GitServerDbContext(DbContextOptions<GitServerDbContext> options) : DbContext(options)
{
    /// <summary>Gets the assignments stored in the database.</summary>
    public DbSet<Assignment> Assignments => Set<Assignment>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GitServerDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
