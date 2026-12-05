using GitServerDomain.Entities;

namespace GitServerApplication.Repositories;

/// <summary>Provides persistence operations for assignments.</summary>
public interface IAssignmentRepository
{
    /// <summary>Persists an assignment.</summary>
    Task AddAsync(Assignment assignment, CancellationToken cancellationToken);

    /// <summary>Finds an assignment by its identifier.</summary>
    Task<Assignment?> GetByIdAsync(Guid assignmentId, CancellationToken cancellationToken);

    /// <summary>Finds assignments due at or after the supplied UTC instant, ordered by due date and identifier.</summary>
    Task<IReadOnlyList<Assignment>> GetActiveAsync(
        DateTimeOffset currentUtc,
        CancellationToken cancellationToken);
}
