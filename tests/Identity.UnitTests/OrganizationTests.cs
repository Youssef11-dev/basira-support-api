using Basira.BuildingBlocks.Domain;
using Basira.Modules.Identity.Domain.Organizations;

namespace Basira.Modules.Identity.UnitTests;

public class OrganizationTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_with_valid_name_trims_it_and_sets_fields()
    {
        var org = Organization.Create("  Acme  ", Now);

        Assert.Equal("Acme", org.Name);

        Assert.NotEqual(Guid.Empty, org.Id);

        Assert.Equal(Now, org.CreatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_with_empty_name_throws(string name)
    {
        Assert.Throws<DomainException>(() => Organization.Create(name, Now));
    }

    [Fact]
    public void Create_with_too_long_name_throws()
    {
        var name = new string('a', Organization.NameMaxLength + 1);

        Assert.Throws<DomainException>(() => Organization.Create(name, Now));
    }
    [Fact]
    public void Rename_with_valid_name_trims_and_updates_name()
    {
        var org = Organization.Create("  Acme  ", Now);

        org.Rename(" Acme2  ");

        Assert.Equal("Acme2", org.Name);
        
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_with_empty_name_throws(string name)
    {
        var org = Organization.Create("  Acme  ", Now);

        Assert.Throws<DomainException>(() => org.Rename(name));

    }
    [Fact]
    public void Rename_with_too_long_name_throws()
    {
        var org = Organization.Create("  Acme  ", Now);

        var name = new string('a', Organization.NameMaxLength + 1);
        
        Assert.Throws<DomainException>(() => org.Rename(name));
    }


}