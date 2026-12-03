using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Application.Models;

public sealed class UserUpdateRequest
{
    [Required, MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MinLength(8), MaxLength(72)]
    public string? NewPassword { get; set; }

    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}
