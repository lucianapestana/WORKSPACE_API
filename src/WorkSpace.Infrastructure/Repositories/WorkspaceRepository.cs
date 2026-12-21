using Microsoft.EntityFrameworkCore;
using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Persistence;

namespace WorkSpace.Infrastructure.Repositories;

internal sealed class WorkspaceRepository(WorkSpaceDbContext dbContext) : IWorkspaceRepository
{
    public Task<Workspace?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        dbContext.Workspaces.SingleOrDefaultAsync(workspace => workspace.Id == id, cancellationToken);

    public async Task<PageResult<Workspace>> SearchAsync(
        string? searchTerm,
        int page,
        int pageSize,
        bool includeUnpublished,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Workspaces.AsNoTracking().AsQueryable();
        if (!includeUnpublished)
            query = query.Where(workspace => workspace.IsPublished);
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(workspace => workspace.Name.Contains(searchTerm)
                || workspace.Address.Contains(searchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(workspace => workspace.Name).ThenBy(workspace => workspace.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PageResult<Workspace>(items, page, pageSize, totalCount);
    }

    public async Task AddAsync(Workspace workspace, CancellationToken cancellationToken = default)
    {
        await dbContext.Workspaces.AddAsync(workspace, cancellationToken);
    }
}
