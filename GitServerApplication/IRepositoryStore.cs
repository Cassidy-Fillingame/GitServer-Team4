using GitServerDomain;

namespace GitServerApplication;

public interface IRepositoryStore
{
    Task<bool> ExistsAsync(int studentId, int assignmentId);

    Task AddAsync(Repository repository);
}