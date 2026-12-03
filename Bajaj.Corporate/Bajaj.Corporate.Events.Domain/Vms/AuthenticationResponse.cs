namespace Bajaj.Corporate.Events.Domain.Vms;

public sealed class AuthenticationResponse
{
    public bool IsAuthenticated { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public string Message { get; set; } = string.Empty;
}
