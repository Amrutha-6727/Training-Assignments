using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Application.Models;

public sealed class LoginRequest
{
    [Required, MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
