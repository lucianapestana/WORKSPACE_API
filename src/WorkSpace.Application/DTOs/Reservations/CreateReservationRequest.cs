namespace WorkSpace.Application.DTOs.Reservations;

public sealed record CreateReservationRequest(
    int RoomId,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);
