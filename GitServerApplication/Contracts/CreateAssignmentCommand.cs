namespace GitServerApplication.Contracts;

/// <summary>Describes the values needed to create an assignment.</summary>
public sealed record CreateAssignmentCommand(
    string Name,
    string Description,
    DateTimeOffset DueDate);
