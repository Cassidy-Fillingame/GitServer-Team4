namespace GitServerApplication.Contracts;

/// <summary>Represents an assignment after it has been created and persisted.</summary>
public sealed record CreatedAssignment(
    Guid AssignmentId,
    string Name,
    string Description,
    DateTimeOffset DueDate);
