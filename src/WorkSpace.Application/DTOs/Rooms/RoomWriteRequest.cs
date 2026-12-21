namespace WorkSpace.Application.DTOs.Rooms;

public sealed record RoomWriteRequest(string Name, int Capacity, IReadOnlyCollection<string>? Amenities);
