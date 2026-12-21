using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSpace.API.Models.Workspaces;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Workspaces;
using WorkSpace.Application.Features.Workspaces;

namespace WorkSpace.API.Controllers;

[ApiController]
[Route("api/workspaces")]
public sealed class WorkspacesController(WorkspaceService workspaceService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PageResult<WorkspaceResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResult<WorkspaceResponse>>> Search(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await workspaceService.SearchAsync(search, page, pageSize, User.IsInRole("Administrator"), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(WorkspaceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkspaceResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await workspaceService.GetByIdAsync(id, User.IsInRole("Administrator"), cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(WorkspaceResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<WorkspaceResponse>> Create(WorkspaceApiRequest request, CancellationToken cancellationToken)
    {
        var response = await workspaceService.CreateAsync(ToRequest(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(WorkspaceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkspaceResponse>> Update(int id, WorkspaceApiRequest request, CancellationToken cancellationToken)
    {
        var response = await workspaceService.UpdateAsync(id, ToRequest(request), cancellationToken);
        return Ok(response);
    }

    [HttpPost("{id:int}/publish")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Publish(int id, CancellationToken cancellationToken)
    {
        await workspaceService.PublishAsync(id, cancellationToken);
        return NoContent();
    }

    private static WorkspaceWriteRequest ToRequest(WorkspaceApiRequest request) =>
        new(request.Name, request.Description, request.Address);
}
