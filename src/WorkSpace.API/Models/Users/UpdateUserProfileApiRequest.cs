using System.ComponentModel.DataAnnotations;

namespace WorkSpace.API.Models.Users;

public sealed class UpdateUserProfileApiRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;
}
