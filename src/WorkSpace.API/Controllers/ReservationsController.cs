using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSpace.API.Models;
using WorkSpace.API.Models.Reservations;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Reservations;
using WorkSpace.Application.Exceptions;
using WorkSpace.Application.Features.Reservations;

namespace WorkSpace.API.Controllers;

[ApiController]
[Route("api/reservations")]
[Authorize]
public sealed class ReservationsController(ReservationService reservationService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PageResult<ReservationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResult<ReservationResponse>>> Search(
        [FromQuery] ReservationSearchApiRequest filters,
        CancellationToken cancellationToken)
    {
        var criteria = new ReservationSearchCriteria(
            filters.UserId,
            filters.RoomId,
            filters.Status,
            filters.StartsAtOrAfter,
            filters.StartsBefore,
            filters.Page,
            filters.PageSize);
        var result = await reservationService.SearchAsync(
            GetUserId(), User.IsInRole("Administrator"), criteria, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservationResponse>> Create(
        CreateReservationApiRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        var response = await reservationService.CreateAsync(
            userId,
            new CreateReservationRequest(request.RoomId, request.StartsAt, request.EndsAt),
            cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var isAdministrator = User.IsInRole("Administrator");
        await reservationService.CancelAsync(id, GetUserId(), isAdministrator, cancellationToken);
        return NoContent();
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userId, out var parsedUserId))
            throw new AuthenticationFailedException();
        return parsedUserId;
    }
}
