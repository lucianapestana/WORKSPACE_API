using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSpace.API.Models.Rooms;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Rooms;
using WorkSpace.Application.Features.Rooms;

namespace WorkSpace.API.Controllers;

[ApiController]
public sealed class RoomsController(RoomService roomService) : ControllerBase
{
    [HttpGet("/api/workspaces/{workspaceId:int}/rooms")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PageResult<RoomResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResult<RoomResponse>>> Search(
        int workspaceId,
        [FromQuery] int? minimumCapacity,
        [FromQuery] int? maximumCapacity,
        [FromQuery] bool? isAvailable,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await roomService.SearchAsync(
            workspaceId, minimumCapacity, maximumCapacity, isAvailable, page, pageSize,
            User.IsInRole("Administrator"), cancellationToken);
        return Ok(result);
    }

    [HttpGet("/api/rooms/{id:int}", Name = "GetRoomById")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var response = await roomService.GetByIdAsync(id, User.IsInRole("Administrator"), cancellationToken);
        return Ok(response);
    }

    [HttpPost("/api/workspaces/{workspaceId:int}/rooms")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponse>> Create(
        int workspaceId,
        RoomApiRequest request,
        CancellationToken cancellationToken)
    {
        var response = await roomService.CreateAsync(workspaceId, ToRequest(request), cancellationToken);
        return CreatedAtRoute("GetRoomById", new { id = response.Id }, response);
    }

    [HttpPut("/api/rooms/{id:int}")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoomResponse>> Update(int id, RoomApiRequest request, CancellationToken cancellationToken)
    {
        var response = await roomService.UpdateAsync(id, ToRequest(request), cancellationToken);
        return Ok(response);
    }

    [HttpPatch("/api/rooms/{id:int}/availability")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetAvailability(
        int id,
        RoomAvailabilityApiRequest request,
        CancellationToken cancellationToken)
    {
        await roomService.SetAvailabilityAsync(id, request.IsAvailable, cancellationToken);
        return NoContent();
    }

    private static RoomWriteRequest ToRequest(RoomApiRequest request) =>
        new(request.Name, request.Capacity, request.Amenities);
}
