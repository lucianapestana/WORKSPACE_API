using WorkSpace.Application.Common;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Application.Abstractions.Persistence;

public interface IWorkspaceRepository
{
    Task<Workspace?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<PageResult<Workspace>> SearchAsync(
        string? searchTerm,
        int page,
        int pageSize,
        bool includeUnpublished,
        CancellationToken cancellationToken = default);

    Task AddAsync(Workspace workspace, CancellationToken cancellationToken = default);
}
