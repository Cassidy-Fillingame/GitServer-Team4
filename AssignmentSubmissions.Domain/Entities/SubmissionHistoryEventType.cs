namespace AssignmentSubmissions.Domain.Entities;

/// <summary>
/// The kind of event recorded for a submission.
/// </summary>
public enum SubmissionHistoryEventType
{
    /// <summary>
    /// The student first submitted work.
    /// </summary>
    Submitted,

    /// <summary>
    /// The submission content was modified.
    /// </summary>
    Modified,

    /// <summary>
    /// An instructor reviewed the submission.
    /// </summary>
    Reviewed
}
