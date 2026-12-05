using Domain.Users;

namespace Application.Users;

public class UserService(IUserRepository users)
{
    public async Task<User> CreateUserAsync(string name, Role role)
    {
        var user = User.Create(name, role);
        await users.AddAsync(user);
        return user;
    }

    public Task<User?> GetUserAsync(Guid id) => users.GetByIdAsync(id);
}
