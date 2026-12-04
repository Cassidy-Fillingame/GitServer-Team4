namespace AssignmentSubmissions.Domain.Entities;

/// <summary>
/// The lifecycle state of an assignment submission.
/// </summary>
public enum SubmissionStatus
{
    /// <summary>
    /// Work has been saved but not submitted.
    /// </summary>
    Draft,

    /// <summary>
    /// Work has been submitted for review.
    /// </summary>
    Submitted,

    /// <summary>
    /// The submitted work has been graded.
    /// </summary>
    Graded,

    /// <summary>
    /// An instructor has reviewed the submission.
    /// </summary>
    Reviewed
}
