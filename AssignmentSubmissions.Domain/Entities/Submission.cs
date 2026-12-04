namespace AssignmentSubmissions.Domain.Entities;

/// <summary>
/// A student's work for an assignment.
/// </summary>
public sealed class Submission
{
    private Submission()
    {
        Content = string.Empty;
    }

    /// <summary>
    /// Creates a submission record.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="assignmentId">The associated assignment identifier.</param>
    /// <param name="studentId">The submitting student's identifier.</param>
    /// <param name="content">The submitted work.</param>
    /// <param name="status">The submission status.</param>
    /// <param name="submittedAtUtc">The submission time, if the work was submitted.</param>
    public Submission(Guid submissionId, Guid assignmentId, Guid studentId, string content, SubmissionStatus status, DateTimeOffset? submittedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(content);
        SubmissionId = submissionId;
        AssignmentId = assignmentId;
        StudentId = studentId;
        Content = content;
        Status = status;
        SubmittedAtUtc = submittedAtUtc;
        if (submittedAtUtc.HasValue)
        {
            HistoryEvents.Add(new SubmissionHistoryEvent(
                Guid.NewGuid(),
                submissionId,
                SubmissionHistoryEventType.Submitted,
                submittedAtUtc.Value,
                "Submission submitted."));
        }
    }

    /// <summary>
    /// Gets the submission identifier.
    /// </summary>
    public Guid SubmissionId { get; private set; }

    /// <summary>
    /// Gets the associated assignment identifier.
    /// </summary>
    public Guid AssignmentId { get; private set; }

    /// <summary>
    /// Gets the submitting student's identifier.
    /// </summary>
    public Guid StudentId { get; private set; }

    /// <summary>
    /// Gets the submitted work.
    /// </summary>
    public string Content { get; private set; }

    /// <summary>
    /// Gets the submission status.
    /// </summary>
    public SubmissionStatus Status { get; private set; }

    /// <summary>
    /// Gets the submission time in UTC, or <see langword="null"/> for a draft.
    /// </summary>
    public DateTimeOffset? SubmittedAtUtc { get; private set; }

    /// <summary>
    /// Gets the immutable events recorded for this submission.
    /// </summary>
    public ICollection<SubmissionHistoryEvent> HistoryEvents { get; private set; } = new List<SubmissionHistoryEvent>();

    /// <summary>
    /// Marks this submission as reviewed by an instructor.
    /// </summary>
    /// <param name="reviewedAtUtc">The UTC time when the instructor reviewed the submission.</param>
    public void MarkAsReviewed(DateTimeOffset reviewedAtUtc)
    {
        if (Status == SubmissionStatus.Reviewed)
        {
            return;
        }

        Status = SubmissionStatus.Reviewed;
        HistoryEvents.Add(new SubmissionHistoryEvent(
            Guid.NewGuid(),
            SubmissionId,
            SubmissionHistoryEventType.Reviewed,
            reviewedAtUtc,
            "Submission reviewed by an instructor."));
    }

    /// <summary>
    /// Updates the submitted content and records a modification event.
    /// </summary>
    /// <param name="content">The updated submission content.</param>
    /// <param name="modifiedAtUtc">The UTC time when the content was modified.</param>
    public void ModifyContent(string content, DateTimeOffset modifiedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content == Content)
        {
            return;
        }

        Content = content;
        HistoryEvents.Add(new SubmissionHistoryEvent(
            Guid.NewGuid(),
            SubmissionId,
            SubmissionHistoryEventType.Modified,
            modifiedAtUtc,
            "Submission content modified."));
    }

    /// <summary>
    /// Gets the associated assignment.
    /// </summary>
    public Assignment Assignment { get; private set; } = null!;

    /// <summary>
    /// Gets the submitting student.
    /// </summary>
    public Student Student { get; private set; } = null!;
}
