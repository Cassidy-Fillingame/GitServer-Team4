using GitServerApplication.Contracts;
using GitServerApplication.Repositories;
using GitServerDomain.Entities;

namespace GitServerApplication.Services;

/// <summary>Implements assignment use cases.</summary>
public sealed class AssignmentService(IAssignmentRepository assignmentRepository) : IAssignmentService
{
    /// <inheritdoc />
    public async Task<CreatedAssignment> CreateAsync(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var assignment = Assignment.Create(command.Name, command.Description, command.DueDate);
        await assignmentRepository.AddAsync(assignment, cancellationToken);

        return new CreatedAssignment(
            assignment.AssignmentId,
            assignment.Name,
            assignment.Description,
            assignment.DueDate);
    }

    /// <inheritdoc />
    public async Task<CreatedAssignment?> GetByIdAsync(
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        var assignment = await assignmentRepository.GetByIdAsync(assignmentId, cancellationToken);
        if (assignment is null)
        {
            return null;
        }

        return new CreatedAssignment(
            assignment.AssignmentId,
            assignment.Name,
            assignment.Description,
            assignment.DueDate);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CreatedAssignment>> GetActiveAsync(
        CancellationToken cancellationToken)
    {
        var assignments = await assignmentRepository.GetActiveAsync(
            DateTimeOffset.UtcNow,
            cancellationToken);

        return assignments
            .Select(assignment => new CreatedAssignment(
                assignment.AssignmentId,
                assignment.Name,
                assignment.Description,
                assignment.DueDate))
            .ToArray();
    }
}
