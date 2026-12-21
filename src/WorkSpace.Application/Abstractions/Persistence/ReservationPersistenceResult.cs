namespace WorkSpace.Application.Abstractions.Persistence;

public enum ReservationPersistenceResult
{
    Created = 1,
    Conflict = 2,
    RoomUnavailable = 3
}
