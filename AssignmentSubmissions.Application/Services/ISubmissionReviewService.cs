namespace AssignmentSubmissions.Application.Services;

/// <summary>
/// Coordinates the instructor submission review workflow.
/// </summary>
public interface ISubmissionReviewService
{
    /// <summary>
    /// Marks a submission as reviewed.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns><see langword="true"/> when the submission exists and is marked reviewed.</returns>
    Task<bool> MarkAsReviewedAsync(Guid submissionId, CancellationToken cancellationToken);
}
