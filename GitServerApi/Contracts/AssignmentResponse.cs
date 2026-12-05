namespace GitServerApi.Contracts;

/// <summary>Represents an assignment returned by the API.</summary>
public sealed record AssignmentResponse(
    Guid AssignmentId,
    string Name,
    string Description,
    DateTimeOffset DueDate);
