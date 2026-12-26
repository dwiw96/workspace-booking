namespace WorkspaceBooking.Api.Entities;

public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string FullName { get; set; }
    public required string PasswordHash { get; set; }
    public Guid DivisionId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedById { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedById { get; set; }

    // References
    public Division? Division { get; set; }

    // Referenced by
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}