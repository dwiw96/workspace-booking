using Microsoft.EntityFrameworkCore;
using WorkspaceBooking.Api.Entities;

namespace WorkspaceBooking.Api.Data;

public class WorkspaceBookingDbContext : DbContext
{
    public WorkspaceBookingDbContext(DbContextOptions<WorkspaceBookingDbContext> options) : base(options)
    {
    }

    public DbSet<Division> Divisions => Set<Division>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WorkspaceBookingDbContext).Assembly);
    }
}