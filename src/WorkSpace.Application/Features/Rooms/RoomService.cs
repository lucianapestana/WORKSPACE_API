using WorkSpace.Application.Abstractions.Persistence;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Rooms;
using WorkSpace.Application.Exceptions;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Exceptions;

namespace WorkSpace.Application.Features.Rooms;

public sealed class RoomService(
    IRoomRepository roomRepository,
    IWorkspaceRepository workspaceRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<PageResult<RoomResponse>> SearchAsync(
        int workspaceId,
        int? minimumCapacity,
        int? maximumCapacity,
        bool? isAvailable,
        int page,
        int pageSize,
        bool includeUnpublishedWorkspace,
        CancellationToken cancellationToken = default)
    {
        ValidateFilters(minimumCapacity, maximumCapacity, page, pageSize);
        var workspace = await workspaceRepository.GetByIdAsync(workspaceId, cancellationToken)
            ?? throw new NotFoundException("Workspace", workspaceId);
        if (!includeUnpublishedWorkspace && !workspace.IsPublished)
            throw new NotFoundException("Workspace", workspaceId);

        var result = await roomRepository.SearchAsync(
            workspaceId, minimumCapacity, maximumCapacity, isAvailable, page, pageSize, cancellationToken);
        return new PageResult<RoomResponse>(result.Items.Select(ToResponse).ToArray(), page, pageSize, result.TotalCount);
    }

    public async Task<RoomResponse> CreateAsync(int workspaceId, RoomWriteRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        _ = await workspaceRepository.GetByIdAsync(workspaceId, cancellationToken)
            ?? throw new NotFoundException("Workspace", workspaceId);
        var room = Room.Create(workspaceId, request.Name, request.Capacity, request.Amenities);
        await roomRepository.AddAsync(room, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToResponse(room);
    }

    public async Task<RoomResponse> GetByIdAsync(int roomId, bool includeUnpublishedWorkspace, CancellationToken cancellationToken = default)
    {
        var room = await roomRepository.GetByIdAsync(roomId, cancellationToken)
            ?? throw new NotFoundException("Room", roomId);
        var workspace = await workspaceRepository.GetByIdAsync(room.WorkspaceId, cancellationToken)
            ?? throw new NotFoundException("Workspace", room.WorkspaceId);
        if (!includeUnpublishedWorkspace && !workspace.IsPublished)
            throw new NotFoundException("Room", roomId);
        return ToResponse(room);
    }

    public async Task<RoomResponse> UpdateAsync(int roomId, RoomWriteRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var room = await roomRepository.GetByIdAsync(roomId, cancellationToken)
            ?? throw new NotFoundException("Room", roomId);
        room.UpdateDetails(request.Name, request.Capacity, request.Amenities);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToResponse(room);
    }

    public async Task SetAvailabilityAsync(int roomId, bool isAvailable, CancellationToken cancellationToken = default)
    {
        var room = await roomRepository.GetByIdAsync(roomId, cancellationToken)
            ?? throw new NotFoundException("Room", roomId);
        room.SetAvailability(isAvailable);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateFilters(int? minimumCapacity, int? maximumCapacity, int page, int pageSize)
    {
        if (page < 1 || pageSize is < 1 or > 100 || (long)(page - 1) * pageSize > int.MaxValue)
            throw new DomainException("Page must be positive and pageSize must be between 1 and 100.");
        if (minimumCapacity is <= 0 || maximumCapacity is <= 0)
            throw new DomainException("Capacity filters must be greater than zero.");
        if (minimumCapacity.HasValue && maximumCapacity.HasValue && minimumCapacity > maximumCapacity)
            throw new DomainException("Minimum capacity cannot exceed maximum capacity.");
    }

    private static RoomResponse ToResponse(Room room) => new(
        room.Id, room.WorkspaceId, room.Name, room.Capacity, room.Amenities.ToArray(), room.IsAvailable, room.CreatedAtUtc);
}
