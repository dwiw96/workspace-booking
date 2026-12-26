namespace WorkspaceBooking.Api.Entities;

public class UserRole
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public DateTimeOffset AssignedAt { get; set; }
    public Guid? AssignedById { get; set; }

    // References
    public User? User { get; set; }
    public Role? Role { get; set; }
}