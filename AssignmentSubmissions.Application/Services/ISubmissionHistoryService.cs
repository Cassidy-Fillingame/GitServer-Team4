using AssignmentSubmissions.Domain.Entities;

namespace AssignmentSubmissions.Application.Services;

/// <summary>
/// Retrieves the lifecycle history of submissions.
/// </summary>
public interface ISubmissionHistoryService
{
    /// <summary>
    /// Gets chronological history events for a submission.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>History events, or null when the submission does not exist.</returns>
    Task<IReadOnlyList<SubmissionHistoryEvent>?> GetHistoryAsync(
        Guid submissionId,
        CancellationToken cancellationToken);
}
