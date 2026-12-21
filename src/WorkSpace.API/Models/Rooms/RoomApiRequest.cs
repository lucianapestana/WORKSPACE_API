using System.ComponentModel.DataAnnotations;

namespace WorkSpace.API.Models.Rooms;

public sealed class RoomApiRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Range(1, 500)]
    public int Capacity { get; init; }

    [MaxLength(20)]
    public string[]? Amenities { get; init; }
}
