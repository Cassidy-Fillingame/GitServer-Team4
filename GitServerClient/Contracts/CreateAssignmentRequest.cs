namespace GitServerClient.Contracts;

/// <summary>Payload submitted when an instructor creates an assignment.</summary>
public sealed record CreateAssignmentRequest
{
    /// <summary>Gets the assignment name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the assignment description.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the due date and time, including its UTC offset.</summary>
    public required DateTimeOffset DueDate { get; init; }
}
