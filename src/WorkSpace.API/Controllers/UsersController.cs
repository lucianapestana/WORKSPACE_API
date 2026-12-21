using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkSpace.API.Models.Users;
using WorkSpace.Application.Common;
using WorkSpace.Application.DTOs.Users;
using WorkSpace.Application.Exceptions;
using WorkSpace.Application.Features.Users;

namespace WorkSpace.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(UserService userService) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserResponse>> GetCurrent(CancellationToken cancellationToken)
    {
        var response = await userService.GetByIdAsync(GetUserId(), cancellationToken);
        return Ok(response);
    }

    [HttpPatch("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserResponse>> UpdateCurrent(
        UpdateUserProfileApiRequest request,
        CancellationToken cancellationToken)
    {
        var response = await userService.UpdateNameAsync(
            GetUserId(), new UpdateUserProfileRequest(request.Name), cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(typeof(PageResult<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResult<UserResponse>>> Search(
        [FromQuery] string? search,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await userService.SearchAsync(
            GetUserId(), new UserSearchCriteria(search, isActive, page, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetStatus(
        int id,
        SetUserStatusApiRequest request,
        CancellationToken cancellationToken)
    {
        await userService.SetActiveAsync(GetUserId(), id, request.IsActive!.Value, cancellationToken);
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
