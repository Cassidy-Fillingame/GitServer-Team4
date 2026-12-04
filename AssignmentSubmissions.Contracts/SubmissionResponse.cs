namespace AssignmentSubmissions.Contracts;

/// <summary>
/// Submission details returned to an instructor.
/// </summary>
/// <param name="SubmissionId">The submission identifier.</param>
/// <param name="StudentName">The submitting student's display name.</param>
/// <param name="SubmittedAtUtc">The UTC submission time, or null for a draft.</param>
/// <param name="Status">The submission status.</param>
/// <param name="Content">The submitted work content.</param>
public sealed record SubmissionResponse(Guid SubmissionId, string StudentName, DateTimeOffset? SubmittedAtUtc, string Status, string Content);
