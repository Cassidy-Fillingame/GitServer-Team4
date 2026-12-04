using GitServerApplication;
using GitServerDomain;
using GitServerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GitServerInfrastructure;

public class SubmissionStore : ISubmissionStore
{
    private readonly GitServerDbContext _context;

    public SubmissionStore(GitServerDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Submission submission)
    {
        await _context.Submissions.AddAsync(submission);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Submission>> GetByAssignmentAsync(
        int studentId,
        int assignmentId)
    {
        return await _context.Submissions
            .Where(submission =>
                submission.StudentId == studentId &&
                submission.AssignmentId == assignmentId)
            .OrderBy(submission => submission.SubmittedAt)
            .ToListAsync();
    }
}