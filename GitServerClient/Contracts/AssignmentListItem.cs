namespace GitServerClient.Contracts;

/// <summary>Represents an active assignment displayed on the student dashboard.</summary>
public sealed record AssignmentListItem(
    Guid AssignmentId,
    string Name,
    string Description,
    DateTimeOffset DueDate);
