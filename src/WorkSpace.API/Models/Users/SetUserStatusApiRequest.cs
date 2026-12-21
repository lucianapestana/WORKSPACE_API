using System.ComponentModel.DataAnnotations;

namespace WorkSpace.API.Models.Users;

public sealed class SetUserStatusApiRequest
{
    [Required]
    public bool? IsActive { get; init; }
}
