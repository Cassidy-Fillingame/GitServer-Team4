namespace AssignmentSubmissions.Contracts;

/// <summary>
/// A submission lifecycle event returned to an instructor.
/// </summary>
/// <param name="SubmissionHistoryEventId">The history event identifier.</param>
/// <param name="EventType">The type of lifecycle event.</param>
/// <param name="TimestampUtc">The event timestamp in UTC.</param>
/// <param name="Description">A human-readable event description.</param>
public sealed record SubmissionHistoryResponse(
    Guid SubmissionHistoryEventId,
    string EventType,
    DateTimeOffset TimestampUtc,
    string Description);
