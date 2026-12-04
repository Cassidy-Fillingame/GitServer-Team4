namespace AssignmentSubmissions.Domain.Entities;

/// <summary>
/// An immutable lifecycle event associated with a submission.
/// </summary>
public sealed class SubmissionHistoryEvent
{
    /// <summary>
    /// The maximum length of an event description.
    /// </summary>
    public const int MaximumDescriptionLength = 1000;

    private SubmissionHistoryEvent()
    {
        Description = string.Empty;
    }

    /// <summary>
    /// Creates a submission history event.
    /// </summary>
    /// <param name="submissionHistoryEventId">The history event identifier.</param>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="eventType">The event type.</param>
    /// <param name="timestampUtc">The event timestamp.</param>
    /// <param name="description">A human-readable event description.</param>
    public SubmissionHistoryEvent(
        Guid submissionHistoryEventId,
        Guid submissionId,
        SubmissionHistoryEventType eventType,
        DateTimeOffset timestampUtc,
        string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        if (description.Length > MaximumDescriptionLength)
        {
            throw new ArgumentOutOfRangeException(nameof(description), $"Description cannot exceed {MaximumDescriptionLength} characters.");
        }

        SubmissionHistoryEventId = submissionHistoryEventId;
        SubmissionId = submissionId;
        EventType = eventType;
        TimestampUtc = timestampUtc.ToUniversalTime();
        Description = description;
    }

    /// <summary>
    /// Gets the history event identifier.
    /// </summary>
    public Guid SubmissionHistoryEventId { get; private set; }

    /// <summary>
    /// Gets the associated submission identifier.
    /// </summary>
    public Guid SubmissionId { get; private set; }

    /// <summary>
    /// Gets the event type.
    /// </summary>
    public SubmissionHistoryEventType EventType { get; private set; }

    /// <summary>
    /// Gets the UTC event timestamp.
    /// </summary>
    public DateTimeOffset TimestampUtc { get; private set; }

    /// <summary>
    /// Gets the event description.
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Gets the associated submission.
    /// </summary>
    public Submission Submission { get; private set; } = null!;
}
