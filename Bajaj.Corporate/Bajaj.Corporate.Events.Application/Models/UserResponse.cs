namespace Bajaj.Corporate.Events.Application.Models;

public sealed record UserResponse(int UserId, string UserName, string Email, int RoleId);
