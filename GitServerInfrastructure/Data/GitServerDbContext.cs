using GitServerDomain;
using Microsoft.EntityFrameworkCore;

namespace GitServerInfrastructure.Data;

public class GitServerDbContext : DbContext
{
    public GitServerDbContext(DbContextOptions<GitServerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Repository> Repositories => Set<Repository>();

    public DbSet<Submission> Submissions => Set<Submission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Repository>()
            .HasIndex(repository => new
            {
                repository.StudentId,
                repository.AssignmentId
            })
            .IsUnique();
    }
}