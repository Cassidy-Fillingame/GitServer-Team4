namespace AssignmentSubmissions.Domain.Entities;

/// <summary>
/// An assignment to which students can submit work.
/// </summary>
public sealed class Assignment
{
    private Assignment()
    {
        Title = string.Empty;
    }

    /// <summary>
    /// Creates an assignment.
    /// </summary>
    /// <param name="assignmentId">The assignment identifier.</param>
    /// <param name="title">The assignment title.</param>
    public Assignment(Guid assignmentId, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        AssignmentId = assignmentId;
        Title = title;
    }

    /// <summary>
    /// Gets the assignment identifier.
    /// </summary>
    public Guid AssignmentId { get; private set; }

    /// <summary>
    /// Gets the assignment title.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Gets submissions associated with this assignment.
    /// </summary>
    public ICollection<Submission> Submissions { get; private set; } = new List<Submission>();
}
