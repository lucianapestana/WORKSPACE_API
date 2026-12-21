using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Workspaces;
using WorkSpace.Application.Exceptions;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Application.Features.Workspaces;

public sealed class WorkspaceService(IWorkspaceRepository workspaceRepository, IUnitOfWork unitOfWork)
{
    public async Task<PageResult<WorkspaceResponse>> SearchAsync(
        string? searchTerm,
        int page,
        int pageSize,
        bool includeUnpublished,
        CancellationToken cancellationToken = default)
    {
        ValidatePage(page, pageSize);
        if (searchTerm?.Length > 256)
            throw new DomainException("Search term must not exceed 256 characters.");
        var result = await workspaceRepository.SearchAsync(
            searchTerm?.Trim(), page, pageSize, includeUnpublished, cancellationToken);
        return new PageResult<WorkspaceResponse>(result.Items.Select(ToResponse).ToArray(), page, pageSize, result.TotalCount);
    }

    public async Task<WorkspaceResponse> GetByIdAsync(int id, bool includeUnpublished, CancellationToken cancellationToken = default)
    {
        var workspace = await workspaceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Workspace", id);
        if (!includeUnpublished && !workspace.IsPublished)
            throw new NotFoundException("Workspace", id);
        return ToResponse(workspace);
    }

    public async Task<WorkspaceResponse> CreateAsync(WorkspaceWriteRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var workspace = Workspace.Create(request.Name, request.Description, request.Address);
        await workspaceRepository.AddAsync(workspace, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToResponse(workspace);
    }

    public async Task<WorkspaceResponse> UpdateAsync(int id, WorkspaceWriteRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var workspace = await workspaceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Workspace", id);
        workspace.UpdateDetails(request.Name, request.Description, request.Address);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToResponse(workspace);
    }

    public async Task PublishAsync(int id, CancellationToken cancellationToken = default)
    {
        var workspace = await workspaceRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Workspace", id);
        workspace.Publish();
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void ValidatePage(int page, int pageSize)
    {
        if (page < 1 || pageSize is < 1 or > 100 || (long)(page - 1) * pageSize > int.MaxValue)
            throw new DomainException("Page must be positive and pageSize must be between 1 and 100.");
    }

    private static WorkspaceResponse ToResponse(Workspace workspace) => new(
        workspace.Id, workspace.Name, workspace.Description, workspace.Address, workspace.IsPublished, workspace.CreatedAtUtc);
}
