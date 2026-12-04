using AssignmentSubmissions.Domain.Entities;
using AssignmentSubmissions.Domain.Repositories;

namespace AssignmentSubmissions.Application.Services;

/// <summary>
/// Implements submission history retrieval.
/// </summary>
public sealed class SubmissionHistoryService(ISubmissionRepository submissionRepository) : ISubmissionHistoryService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<SubmissionHistoryEvent>?> GetHistoryAsync(
        Guid submissionId,
        CancellationToken cancellationToken)
    {
        return submissionRepository.GetHistoryAsync(submissionId, cancellationToken);
    }
}
