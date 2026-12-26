using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkspaceBooking.Api.Entities;

namespace WorkspaceBooking.Api.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .ValueGeneratedNever();

        builder.Property(user => user.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(user => user.PasswordHash)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(user => user.DivisionId)
            .IsRequired();

        builder.Property(user => user.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(user => user.CreatedAt)
            .IsRequired();

        builder.Property(user => user.CreatedById)
            .IsRequired(false);

        builder.Property(user => user.UpdatedAt)
            .IsRequired(false);

        builder.Property(user => user.UpdatedById)
            .IsRequired(false);

        builder.HasOne(user => user.Division)
            .WithMany(division => division.Users)
            .HasForeignKey(user => user.DivisionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(user => user.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(user => user.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}