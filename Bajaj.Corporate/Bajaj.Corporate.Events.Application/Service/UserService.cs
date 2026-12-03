using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Application.Models;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Service;

public sealed class UserService(
    IRepository<User> users,
    IRepository<Role> roles,
    PasswordHashService passwordHashService)
{
    public async Task<List<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default) =>
        (await users.GetAllAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<UserResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToResponse(user);
    }

    public async Task<UserResponse> CreateAsync(UserCreateRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureRoleExistsAsync(request.RoleId, cancellationToken);
        var user = new User
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            PasswordHash = passwordHashService.HashPassword(request.Password),
            RoleId = request.RoleId
        };

        return ToResponse(await users.AddAsync(user, cancellationToken));
    }

    public async Task<UserResponse?> UpdateAsync(int id, UserUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureRoleExistsAsync(request.RoleId, cancellationToken);
        var user = await users.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return null;
        }

        user.UserName = request.UserName.Trim();
        user.Email = request.Email.Trim();
        user.RoleId = request.RoleId;
        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            user.PasswordHash = passwordHashService.HashPassword(request.NewPassword);
        }

        return await users.UpdateAsync(id, user, cancellationToken) ? ToResponse(user) : null;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        users.DeleteAsync(id, cancellationToken);

    private async Task EnsureRoleExistsAsync(int roleId, CancellationToken cancellationToken)
    {
        if (await roles.GetByIdAsync(roleId, cancellationToken) is null)
        {
            throw new ArgumentException("The specified role does not exist.", nameof(roleId));
        }
    }

    private static UserResponse ToResponse(User user) =>
        new(user.UserId, user.UserName, user.Email, user.RoleId);
}
