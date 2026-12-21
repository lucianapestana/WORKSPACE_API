using System.ComponentModel.DataAnnotations;

namespace WorkSpace.API.Models.Workspaces;

public sealed class WorkspaceApiRequest
{
    [Required, StringLength(160, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 1)]
    public string Description { get; init; } = string.Empty;

    [Required, StringLength(500, MinimumLength = 3)]
    public string Address { get; init; } = string.Empty;
}
