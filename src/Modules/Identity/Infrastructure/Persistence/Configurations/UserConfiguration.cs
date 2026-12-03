using Basira.Modules.Identity.Domain.Organizations;
using Basira.Modules.Identity.Domain.Users;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Basira.Modules.Identity.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.FullName).IsRequired().HasMaxLength(User.FullNameMaxLength);

        builder.Property(u => u.Email).IsRequired().HasMaxLength(User.EmailMaxLength);

        builder.Property(u => u.Role).HasConversion<int>();

        builder.Property(u => u.PasswordHash).IsRequired();

        builder.Property(u => u.CreatedAtUtc).IsRequired();

        builder.Property(u => u.IsActive).IsRequired();

        builder.HasOne<Organization>()
    .WithMany()
    .HasForeignKey(u => u.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(u => new { u.OrganizationId, u.Email })
    .IsUnique();
    }
}
