using GitServerDomain;

namespace GitServerApplication;

public class SubmissionService
{
    private readonly ISubmissionStore _submissionStore;

    public SubmissionService(ISubmissionStore submissionStore)
    {
        _submissionStore = submissionStore;
    }

    public async Task<Submission> SubmitAsync(
        int studentId,
        int assignmentId,
        string repositoryUrl,
        DateTime dueDate)
    {
        if (string.IsNullOrWhiteSpace(repositoryUrl))
        {
            throw new ArgumentException("Repository URL is required.");
        }

        var submission = new Submission
        {
            StudentId = studentId,
            AssignmentId = assignmentId,
            RepositoryUrl = repositoryUrl,
            SubmittedAt = DateTime.UtcNow,
            DueDate = dueDate
        };

        await _submissionStore.AddAsync(submission);

        return submission;
    }

    public async Task<List<Submission>> GetSubmissionHistoryAsync(
        int studentId,
        int assignmentId)
    {
        return await _submissionStore.GetByAssignmentAsync(
            studentId,
            assignmentId);
    }
}