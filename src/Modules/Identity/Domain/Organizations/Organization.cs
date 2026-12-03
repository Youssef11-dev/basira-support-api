using System.Xml.Linq;

using Basira.BuildingBlocks.Domain;

namespace Basira.Modules.Identity.Domain.Organizations;

public sealed class Organization : Entity
{
    public const int NameMaxLength = 200;

    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    private Organization() { }

    private Organization(Guid id, string name, DateTime createdAtUtc) : base(id)
    {
        Name = name;
        CreatedAtUtc = createdAtUtc;
    }

    public static Organization Create(string name, DateTime utcNow)
    {
        string trimmed = ValidateName(name);

        return new Organization(Guid.NewGuid(), trimmed, utcNow);
    }
    public void Rename(string newName) => Name = ValidateName(newName);
    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Organization name is required.");

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
            throw new DomainException($"Organization name cannot exceed {NameMaxLength} characters.");
        return trimmed;
    }
}