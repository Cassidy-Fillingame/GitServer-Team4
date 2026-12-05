namespace Domain.Users;

public class User
{
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Role Role { get; private set; } // USER-02: no public setter, fixed at creation

    private User() { } // EF Core

    public static User Create(string name, Role role)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Name is required.");
        if (!Enum.IsDefined(role)) throw new DomainException("Invalid role.");
        return new User { UserId = Guid.NewGuid(), Name = name.Trim(), Role = role };
    }
}
