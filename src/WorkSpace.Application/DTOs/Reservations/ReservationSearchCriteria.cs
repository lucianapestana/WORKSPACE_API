using WorkSpace.Domain.Enums;

namespace WorkSpace.Application.DTOs.Reservations;

public sealed record ReservationSearchCriteria(
    int? UserId,
    int? RoomId,
    ReservationStatus? Status,
    DateTimeOffset? StartsAtOrAfterUtc,
    DateTimeOffset? StartsBeforeUtc,
    int Page,
    int PageSize);
