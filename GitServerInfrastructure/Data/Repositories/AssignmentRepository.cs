using GitServerApplication.Exceptions;
using GitServerApplication.Repositories;
using GitServerDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using GitServerInfrastructure.Data.Configurations;

namespace GitServerInfrastructure.Data.Repositories;

/// <summary>Persists assignments using Entity Framework Core.</summary>
public sealed class AssignmentRepository(GitServerDbContext dbContext) : IAssignmentRepository
{
    /// <inheritdoc />
    public async Task AddAsync(Assignment assignment, CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.Assignments.AddAsync(assignment, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: AssignmentConfiguration.NormalizedNameIndexName
            })
        {
            throw new DuplicateAssignmentNameException(exception);
        }
    }

    /// <inheritdoc />
    public async Task<Assignment?> GetByIdAsync(Guid assignmentId, CancellationToken cancellationToken)
    {
        return await dbContext.Assignments
            .AsNoTracking()
            .SingleOrDefaultAsync(assignment => assignment.AssignmentId == assignmentId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Assignment>> GetActiveAsync(
        DateTimeOffset currentUtc,
        CancellationToken cancellationToken)
    {
        return await dbContext.Assignments
            .AsNoTracking()
            .Where(assignment => assignment.DueDate >= currentUtc)
            .OrderBy(assignment => assignment.DueDate)
            .ThenBy(assignment => assignment.AssignmentId)
            .ToListAsync(cancellationToken);
    }
}
