using GitServerApplication.Contracts;

namespace GitServerApplication.Services;

/// <summary>Provides assignment use cases.</summary>
public interface IAssignmentService
{
    /// <summary>Creates and persists an assignment.</summary>
    Task<CreatedAssignment> CreateAsync(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken);

    /// <summary>Gets an assignment by its identifier.</summary>
    Task<CreatedAssignment?> GetByIdAsync(Guid assignmentId, CancellationToken cancellationToken);

    /// <summary>Gets all active assignments in due-date order.</summary>
    Task<IReadOnlyList<CreatedAssignment>> GetActiveAsync(CancellationToken cancellationToken);
}
