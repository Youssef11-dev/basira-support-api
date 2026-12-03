using Basira.BuildingBlocks.Domain;

namespace Basira.Modules.Identity.Domain.Users;

public sealed class User : Entity
{
    public const int EmailMaxLength = 256;
    public const int FullNameMaxLength = 200;

    public Guid OrganizationId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private User() { }

    private User(
        Guid id, Guid organizationId, string email, string fullName,
        string passwordHash, UserRole role, DateTime createdAtUtc) : base(id)
    {
        OrganizationId = organizationId;
        Email = email;
        FullName = fullName;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAtUtc = createdAtUtc;
    }

    public static User Create(
        Guid organizationId, string email, string fullName,
        string passwordHash, UserRole role, DateTime utcNow)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("A user must belong to an organization.");

        var normalizedEmail = NormalizeEmail(email);

        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required.");
        var trimmedName = fullName.Trim();
        if (trimmedName.Length > FullNameMaxLength)
            throw new DomainException($"Full name cannot exceed {FullNameMaxLength} characters.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");

        EnsureRoleIsDefined(role);

        return new User(
            Guid.NewGuid(), organizationId, normalizedEmail,
            trimmedName, passwordHash, role, utcNow);
    }

    public void ChangeRole(UserRole newRole)
    {
        EnsureRoleIsDefined(newRole);
        Role = newRole;
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;

    public static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        var normalized = email.Trim().ToLowerInvariant();
        if (normalized.Length > EmailMaxLength || !LooksLikeEmail(normalized))
            throw new DomainException("Email is not valid.");

        return normalized;
    }

    private static bool LooksLikeEmail(string value)
    {
        if (value.Any(char.IsWhiteSpace)) return false;

        var parts = value.Split('@');
        return parts.Length == 2
            && parts[0].Length > 0
            && parts[1].Contains('.')
            && !parts[1].StartsWith('.')
            && !parts[1].EndsWith('.');
    }

    private static void EnsureRoleIsDefined(UserRole role)
    {
        if (!Enum.IsDefined(role))
            throw new DomainException("Role is not valid.");
    }
}