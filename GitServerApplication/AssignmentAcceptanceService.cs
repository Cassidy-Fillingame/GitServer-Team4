using GitServerDomain;

namespace GitServerApplication;

public class AssignmentAcceptanceService
{
    private readonly IRepositoryStore _repositoryStore;

    public AssignmentAcceptanceService(IRepositoryStore repositoryStore)
    {
        _repositoryStore = repositoryStore;
    }

    public async Task<bool> AcceptAssignmentAsync(int studentId, int assignmentId)
    {
        bool alreadyAccepted = await _repositoryStore.ExistsAsync(
            studentId,
            assignmentId);

        if (alreadyAccepted)
        {
            return false;
        }

        var repository = new Repository
        {
            StudentId = studentId,
            AssignmentId = assignmentId,
            RepositoryUrl = string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        await _repositoryStore.AddAsync(repository);

        return true;
    }
}