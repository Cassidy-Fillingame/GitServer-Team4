using GitServerDomain;

namespace GitServerApplication;

public interface ISubmissionStore
{
    Task AddAsync(Submission submission);

    Task<List<Submission>> GetByAssignmentAsync(
        int studentId,
        int assignmentId);
}