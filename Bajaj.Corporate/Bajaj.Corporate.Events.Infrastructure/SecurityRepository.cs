
using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;

namespace Bajaj.Corporate.Events.Infrastructure.Repositories;

public sealed class SecurityRepository(DbContext dbContext) : ISecurityRepository
{
    public Task<User?> AuthenticateCredentials(string userName) =>
        dbContext.Users
            .AsNoTracking()
            .Include(user => user.Role)
            .FirstOrDefaultAsync(user => user.UserName == userName);
}

