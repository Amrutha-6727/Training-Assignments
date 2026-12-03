using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Application.Models;
using Bajaj.Corporate.Events.Domain.Vms;

namespace Bajaj.Corporate.Events.Application.Service;

public sealed class SecurityService(
    ISecurityRepository securityRepository,
    PasswordHashService passwordHashService,
    ITokenGenerator tokenGenerator)
{
    public async Task<AuthenticationResponse?> AuthenticateCredentials(LoginRequest request)
    {
        var user = await securityRepository.AuthenticateCredentials(request.UserName);
        if (user?.Role is null || !passwordHashService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return null;
        }

        return new AuthenticationResponse
        {
            IsAuthenticated = true,
            UserName = user.UserName,
            Role = user.Role.RoleName,
            AuthToken = tokenGenerator.GenerateToken(user),
            TokenType = "Bearer",
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(60),
            Message = "Login successful."
        };
    }
}

