using AssignmentSubmissions.Domain.Entities;
using AssignmentSubmissions.Domain.Repositories;
using AssignmentSubmissions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AssignmentSubmissions.Infrastructure.Repositories;

/// <summary>
/// Entity Framework Core implementation of the submission repository.
/// </summary>
public sealed class SubmissionRepository(AssignmentsDbContext dbContext, TimeProvider timeProvider) : ISubmissionRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Assignment>> GetAssignmentsAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Assignments
            .AsNoTracking()
            .OrderBy(assignment => assignment.Title)
            .ThenBy(assignment => assignment.AssignmentId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> AssignmentExistsAsync(Guid assignmentId, CancellationToken cancellationToken)
    {
        return dbContext.Assignments.AnyAsync(
            assignment => assignment.AssignmentId == assignmentId,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Submission>> GetByAssignmentAsync(Guid assignmentId, CancellationToken cancellationToken)
    {
        return await dbContext.Submissions
            .AsNoTracking()
            .Where(submission => submission.AssignmentId == assignmentId)
            .Include(submission => submission.Student)
            .OrderBy(submission => submission.Student.Name)
            .ThenBy(submission => submission.SubmissionId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> MarkAsReviewedAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        var submission = await dbContext.Submissions
            .SingleOrDefaultAsync(
                item => item.SubmissionId == submissionId,
                cancellationToken);
        if (submission is null)
        {
            return false;
        }

        var wasAlreadyReviewed = submission.Status == SubmissionStatus.Reviewed;
        submission.MarkAsReviewed(timeProvider.GetUtcNow());
        if (!wasAlreadyReviewed)
        {
            dbContext.SubmissionHistoryEvents.Add(submission.HistoryEvents.Last());
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SubmissionHistoryEvent>?> GetHistoryAsync(
        Guid submissionId,
        CancellationToken cancellationToken)
    {
        var history = await dbContext.SubmissionHistoryEvents
            .AsNoTracking()
            .Where(item => item.SubmissionId == submissionId)
            .OrderBy(item => item.TimestampUtc)
            .ThenBy(item => item.SubmissionHistoryEventId)
            .ToListAsync(cancellationToken);

        if (history.Count > 0)
        {
            return history;
        }

        var exists = await dbContext.Submissions.AnyAsync(
            submission => submission.SubmissionId == submissionId,
            cancellationToken);
        return exists ? history : null;
    }
}
