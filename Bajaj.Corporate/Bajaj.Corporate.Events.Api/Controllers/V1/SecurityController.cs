using System.Security.Claims;
using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Models;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Domain.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bajaj.Corporate.Events.Api.Controllers.V1;

[Route("api/v{version:apiVersion}/security")]
[ApiController]
[ApiVersion("1.0")]
public sealed class SecurityController(SecurityService securityService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [MapToApiVersion("1.0")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthenticationResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await securityService.AuthenticateCredentials(request);
        return response is null
            ? Unauthorized(new AuthenticationResponse
            {
                IsAuthenticated = false,
                Message = "Please check your credentials."
            })
            : Ok(response);
    }

    [HttpGet("profile")]
    [Authorize]
    [MapToApiVersion("1.0")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Profile() => Ok(new
    {
        UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
        UserName = User.Identity?.Name,
        Role = User.FindFirstValue(ClaimTypes.Role)
    });
}
