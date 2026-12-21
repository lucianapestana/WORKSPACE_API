using Microsoft.EntityFrameworkCore;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Persistence;

public sealed class WorkSpaceDbContext(DbContextOptions<WorkSpaceDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WorkSpaceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
