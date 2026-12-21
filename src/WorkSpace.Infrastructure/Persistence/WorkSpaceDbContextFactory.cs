using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WorkSpace.Infrastructure.Persistence;

public sealed class WorkSpaceDbContextFactory : IDesignTimeDbContextFactory<WorkSpaceDbContext>
{
    public WorkSpaceDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=localhost;Database=WorkSpaceDb;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<WorkSpaceDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new WorkSpaceDbContext(options);
    }
}
