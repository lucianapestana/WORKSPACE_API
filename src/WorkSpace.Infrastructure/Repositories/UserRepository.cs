using Microsoft.EntityFrameworkCore;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Users;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Persistence;

namespace WorkSpace.Infrastructure.Repositories;

internal sealed class UserRepository(WorkSpaceDbContext dbContext) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<UserResponse?> GetProfileByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking()
            .Where(user => user.Id == id)
            .Select(user => new UserResponse(user.Id, user.Name, user.Email, user.Role, user.IsActive, user.CreatedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);

    public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
    }

    public async Task<PageResult<UserResponse>> SearchAsync(
        string? searchTerm,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(user => user.Name.Contains(searchTerm) || user.Email.Contains(searchTerm));
        if (isActive.HasValue)
            query = query.Where(user => user.IsActive == isActive.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(user => user.Name).ThenBy(user => user.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(user => new UserResponse(user.Id, user.Name, user.Email, user.Role, user.IsActive, user.CreatedAtUtc))
            .ToListAsync(cancellationToken);
        return new PageResult<UserResponse>(items, page, pageSize, totalCount);
    }
}
