namespace WorkSpace.Application.DTOs.Workspaces;

public sealed record WorkspaceResponse(
    int Id,
    string Name,
    string Description,
    string Address,
    bool IsPublished,
    DateTimeOffset CreatedAtUtc);
