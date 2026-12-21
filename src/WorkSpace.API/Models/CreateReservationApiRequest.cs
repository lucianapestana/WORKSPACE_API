using System.ComponentModel.DataAnnotations;

namespace WorkSpace.API.Models;

public sealed class CreateReservationApiRequest
{
    [Required]
    public int RoomId { get; init; }

    [Required]
    public DateTimeOffset StartsAt { get; init; }

    [Required]
    public DateTimeOffset EndsAt { get; init; }
}
