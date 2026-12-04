using AssignmentSubmissions.Domain.Entities;

namespace AssignmentSubmissions.Domain.Repositories;

/// <summary>
/// Provides access to assignment submission records.
/// </summary>
public interface ISubmissionRepository
{
    /// <summary>
    /// Gets all assignments available for submission review.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The available assignments.</returns>
    Task<IReadOnlyList<Assignment>> GetAssignmentsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether an assignment exists.
    /// </summary>
    /// <param name="assignmentId">The assignment identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns><see langword="true"/> if the assignment exists.</returns>
    Task<bool> AssignmentExistsAsync(Guid assignmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all submissions associated with an assignment.
    /// </summary>
    /// <param name="assignmentId">The assignment identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The associated submissions, including each student's details.</returns>
    Task<IReadOnlyList<Submission>> GetByAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken);

    /// <summary>
    /// Marks a submission as reviewed and persists the status change.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns><see langword="true"/> if the submission exists and was updated.</returns>
    Task<bool> MarkAsReviewedAsync(Guid submissionId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the chronological history for a submission.
    /// </summary>
    /// <param name="submissionId">The submission identifier.</param>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The history events, or <see langword="null"/> if the submission does not exist.</returns>
    Task<IReadOnlyList<SubmissionHistoryEvent>?> GetHistoryAsync(
        Guid submissionId,
        CancellationToken cancellationToken);
}
