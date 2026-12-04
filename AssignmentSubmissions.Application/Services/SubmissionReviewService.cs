using AssignmentSubmissions.Domain.Repositories;

namespace AssignmentSubmissions.Application.Services;

/// <summary>
/// Implements the instructor submission review workflow.
/// </summary>
public sealed class SubmissionReviewService(ISubmissionRepository submissionRepository) : ISubmissionReviewService
{
    /// <inheritdoc />
    public Task<bool> MarkAsReviewedAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        return submissionRepository.MarkAsReviewedAsync(submissionId, cancellationToken);
    }
}
