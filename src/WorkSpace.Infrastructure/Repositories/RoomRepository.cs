using Microsoft.EntityFrameworkCore;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Persistence;

namespace WorkSpace.Infrastructure.Repositories;

internal sealed class RoomRepository(WorkSpaceDbContext dbContext) : IRoomRepository
{
    public Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Rooms.SingleOrDefaultAsync(room => room.Id == id, cancellationToken);

    public async Task<PageResult<Room>> SearchAsync(
        int workspaceId,
        int? minimumCapacity,
        int? maximumCapacity,
        bool? isAvailable,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Rooms.AsNoTracking().Where(room => room.WorkspaceId == workspaceId);
        if (minimumCapacity.HasValue)
            query = query.Where(room => room.Capacity >= minimumCapacity.Value);
        if (maximumCapacity.HasValue)
            query = query.Where(room => room.Capacity <= maximumCapacity.Value);
        if (isAvailable.HasValue)
            query = query.Where(room => room.IsAvailable == isAvailable.Value);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(room => room.Name).ThenBy(room => room.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PageResult<Room>(items, page, pageSize, totalCount);
    }

    public async Task AddAsync(Room room, CancellationToken cancellationToken = default)
    {
        await dbContext.Rooms.AddAsync(room, cancellationToken);
    }
}
