using System.ComponentModel.DataAnnotations;
using WorkSpace.Domain.Enums;

namespace WorkSpace.API.Models.Reservations;

public sealed class ReservationSearchApiRequest
{
    public int? UserId { get; init; }
    public int? RoomId { get; init; }
    public ReservationStatus? Status { get; init; }
    public DateTimeOffset? StartsAtOrAfter { get; init; }
    public DateTimeOffset? StartsBefore { get; init; }

    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
