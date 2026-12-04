using GitServerApplication;
using GitServerDomain;
using GitServerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GitServerInfrastructure;

public class RepositoryStore : IRepositoryStore
{
    private readonly GitServerDbContext _context;

    public RepositoryStore(GitServerDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(int studentId, int assignmentId)
    {
        return await _context.Repositories.AnyAsync(repository =>
            repository.StudentId == studentId &&
            repository.AssignmentId == assignmentId);
    }

    public async Task AddAsync(Repository repository)
    {
        await _context.Repositories.AddAsync(repository);
        await _context.SaveChangesAsync();
    }
}