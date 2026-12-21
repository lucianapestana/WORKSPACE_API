using WorkSpace.Domain.Enums;

namespace WorkSpace.Application.DTOs.Reservations;

public sealed record ReservationResponse(
    int Id,
    int UserId,
    int RoomId,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc,
    ReservationStatus Status,
    DateTimeOffset CreatedAtUtc);
