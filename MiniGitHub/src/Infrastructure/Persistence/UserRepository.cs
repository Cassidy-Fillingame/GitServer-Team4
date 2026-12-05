using Application.Users;
using Domain.Users;

namespace Infrastructure.Persistence;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public async Task AddAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id) => await db.Users.FindAsync(id);
}
