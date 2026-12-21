namespace WorkSpace.Application.DTOs.Rooms;

public sealed record RoomResponse(
    int Id,
    int WorkspaceId,
    string Name,
    int Capacity,
    IReadOnlyCollection<string> Amenities,
    bool IsAvailable,
    DateTimeOffset CreatedAtUtc);
