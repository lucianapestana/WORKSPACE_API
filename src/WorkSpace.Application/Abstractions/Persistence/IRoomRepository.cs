using WorkSpace.Domain.Entities;
using WorkSpace.Application.Common;

namespace WorkSpace.Application.Abstractions.Persistence;

public interface IRoomRepository
{
    Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PageResult<Room>> SearchAsync(
        int workspaceId,
        int? minimumCapacity,
        int? maximumCapacity,
        bool? isAvailable,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(Room room, CancellationToken cancellationToken = default);
}
