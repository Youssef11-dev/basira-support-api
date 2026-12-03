using Basira.BuildingBlocks.Domain;
using Basira.Modules.Identity.Domain.Users;

namespace Basira.Modules.Identity.UnitTests;

public class UserTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 9, 0, 0, DateTimeKind.Utc);
    private static readonly Guid OrgId = Guid.NewGuid();

    private static User CreateValidUser(string email = "Ali@Example.com") =>
        User.Create(OrgId, email, "  Ali Hassan ", "hash", UserRole.Agent, Now);

    [Fact]
    public void Create_normalizes_email_trims_name_and_starts_active()
    {
        var user = CreateValidUser();

        Assert.Equal("ali@example.com", user.Email);
        Assert.Equal("Ali Hassan", user.FullName);
        Assert.Equal(OrgId, user.OrganizationId);
        Assert.True(user.IsActive);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("a@b")]
    [InlineData("@example.com")]
    [InlineData("a b@example.com")]
    [InlineData("a@@example.com")]
    public void Create_with_invalid_email_throws(string email)
    {
        Assert.Throws<DomainException>(() => CreateValidUser(email));
    }

    [Fact]
    public void Create_with_empty_organization_throws()
    {
        Assert.Throws<DomainException>(() =>
            User.Create(Guid.Empty, "a@b.com", "Ali", "hash", UserRole.Agent, Now));
    }

    [Fact]
    public void Create_with_empty_password_hash_throws()
    {
        Assert.Throws<DomainException>(() =>
            User.Create(OrgId, "a@b.com", "Ali", " ", UserRole.Agent, Now));
    }

    [Fact]
    public void Create_with_undefined_role_throws()
    {
        Assert.Throws<DomainException>(() =>
            User.Create(OrgId, "a@b.com", "Ali", "hash", (UserRole)0, Now));
    }

    [Fact]
    public void Deactivate_then_Activate_toggles_IsActive()
    {
        var user = CreateValidUser();

        user.Deactivate();
        Assert.False(user.IsActive);

        user.Activate();
        Assert.True(user.IsActive);
    }

    [Fact]
    public void ChangeRole_updates_role()
    {
        var user = CreateValidUser();

        user.ChangeRole(UserRole.Admin);

        Assert.Equal(UserRole.Admin, user.Role);
    }
}