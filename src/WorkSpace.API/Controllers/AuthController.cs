using Microsoft.AspNetCore.Mvc;
using WorkSpace.API.Models.Auth;
using WorkSpace.Application.DTOs.Auth;
using WorkSpace.Application.Features.Auth;

namespace WorkSpace.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(
        RegisterApiRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authService.RegisterAsync(
            new RegisterRequest(request.Name, request.Email, request.Password), cancellationToken);
        return Ok(response);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginApiRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(
            new LoginRequest(request.Email, request.Password), cancellationToken);
        return Ok(response);
    }
}
