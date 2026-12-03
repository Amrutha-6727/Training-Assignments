    using Asp.Versioning;
    using Bajaj.Corporate.Events.Application.Models;
    using Bajaj.Corporate.Events.Application.Service;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    namespace Bajaj.Corporate.Events.Api.Controllers.V1;

    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/users")]
    public sealed class UserController(UserService userService, ILogger<UserController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetAll(CancellationToken cancellationToken) =>
            Ok(await userService.GetAllAsync(cancellationToken));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var user = await userService.GetByIdAsync(id, cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponse>> Create([FromBody] UserCreateRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await userService.CreateAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetById), new { version = "1.0", id = user.UserId }, user);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ProblemDetails { Title = "Invalid user data", Detail = exception.Message, Status = StatusCodes.Status400BadRequest });
            }
            catch (DbUpdateException exception)
            {
                logger.LogWarning(exception, "User creation failed because of a database constraint.");
                return Conflict(new ProblemDetails { Title = "User could not be created", Detail = "The email may already be in use or the supplied data conflicts with a database constraint.", Status = StatusCodes.Status409Conflict });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserResponse>> Update(int id, [FromBody] UserUpdateRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var user = await userService.UpdateAsync(id, request, cancellationToken);
                return user is null ? NotFound() : Ok(user);
            }
            catch (ArgumentException exception)
            {
                return BadRequest(new ProblemDetails { Title = "Invalid user data", Detail = exception.Message, Status = StatusCodes.Status400BadRequest });
            }
            catch (DbUpdateException exception)
            {
                logger.LogWarning(exception, "User {UserId} update failed because of a database constraint.", id);
                return Conflict(new ProblemDetails { Title = "User could not be updated", Detail = "The email may already be in use or the supplied data conflicts with a database constraint.", Status = StatusCodes.Status409Conflict });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) =>
            await userService.DeleteAsync(id, cancellationToken) ? NoContent() : NotFound();
    }
