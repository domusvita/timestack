using TimeStack.Application.Common.Abstractions;
using TimeStack.Infrastructure.Persistence;

namespace TimeStack.Infrastructure.Identity;

/// <summary>
/// Retrieves existing users or creates new users by external identifier.
/// </summary>
/// <param name="timeStackDbContext">The database context used to query and persist users.</param>
public class UserProvisioner(TimeStackDbContext timeStackDbContext) : IUserProvisioner
{
    /// <inheritdoc/>
    public async Task<Guid> GetOrCreateAsync(
        string externalId,
        string? email,
        string? name,
        CancellationToken ct = default
    )
    {
        var existingId = timeStackDbContext.Users
            .Where(u => u.ExternalId == externalId)
            .Select(u => u.Id)
            .FirstOrDefault();

        if (existingId != Guid.Empty)
        {
            return existingId;
        }

        var newUser = new ApplicationUser
        {
            ExternalId = externalId,
            Email = email,
            DisplayName = name
        };

        timeStackDbContext.Users.Add(newUser);
        await timeStackDbContext.SaveChangesAsync(ct);

        return newUser.Id;
    }
}