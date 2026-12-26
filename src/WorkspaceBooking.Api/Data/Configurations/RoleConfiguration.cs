using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkspaceBooking.Api.Entities;

namespace WorkspaceBooking.Api.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(role => role.Id);

        builder.Property(role => role.Id)
            .ValueGeneratedNever();

        builder.Property(role => role.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(role => role.Code)
            .IsUnique();

        builder.Property(role => role.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(role => role.Description)
            .HasMaxLength(500);

        builder.Property(role => role.IsSystem)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(role => role.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(role => role.CreatedAt)
            .IsRequired();

        builder.Property(role => role.CreatedById)
            .IsRequired(false);

        builder.Property(role => role.UpdatedAt)
            .IsRequired(false);

        builder.Property(role => role.UpdatedById)
            .IsRequired(false);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(role => role.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(role => role.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}