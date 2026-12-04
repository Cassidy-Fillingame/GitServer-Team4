using AssignmentSubmissions.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissions.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core database context for assignments and submissions.
/// </summary>
public sealed class AssignmentsDbContext(DbContextOptions<AssignmentsDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Gets assignments.
    /// </summary>
    public DbSet<Assignment> Assignments => Set<Assignment>();

    /// <summary>
    /// Gets students.
    /// </summary>
    public DbSet<Student> Students => Set<Student>();

    /// <summary>
    /// Gets submissions.
    /// </summary>
    public DbSet<Submission> Submissions => Set<Submission>();

    /// <summary>
    /// Gets submission lifecycle events.
    /// </summary>
    public DbSet<SubmissionHistoryEvent> SubmissionHistoryEvents => Set<SubmissionHistoryEvent>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssignmentsDbContext).Assembly);
    }
}
