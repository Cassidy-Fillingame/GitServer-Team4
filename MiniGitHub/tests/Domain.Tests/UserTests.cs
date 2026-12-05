using Domain;
using Domain.Users;
using Xunit;

namespace Domain.Tests;

public class UserTests
{
    [Theory]
    [InlineData(Role.Student)]
    [InlineData(Role.Instructor)]
    public void Create_AssignsRoleAtCreation(Role role)
    {
        var user = User.Create("Ada", role);
        Assert.Equal(role, user.Role);
        Assert.NotEqual(Guid.Empty, user.UserId);
    }

    [Fact]
    public void Create_TrimsName() =>
        Assert.Equal("Ada", User.Create("  Ada  ", Role.Student).Name);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsBlankName(string name) =>
        Assert.Throws<DomainException>(() => User.Create(name, Role.Student));

    [Fact]
    public void Create_RejectsUndefinedRole() =>
        Assert.Throws<DomainException>(() => User.Create("Ada", (Role)99));

    [Fact]
    public void Role_HasNoPublicSetter() =>
        Assert.False(typeof(User).GetProperty(nameof(User.Role))!.SetMethod!.IsPublic);
}
