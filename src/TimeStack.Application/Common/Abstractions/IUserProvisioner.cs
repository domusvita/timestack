namespace TimeStack.Application.Common.Abstractions;

/// <summary>
/// Provides operations for retrieving or creating users from external identity information.
/// </summary>
public interface IUserProvisioner
{
    /// <summary>
    /// Gets the ID of the user associated with an external identifier, creating the user if one does not exist.
    /// </summary>
    /// <param name="externalId">The external identifier used to find or create the user.</param>
    /// <param name="email">The user's email address, or <see langword="null"/> if unavailable.</param>
    /// <param name="name">The user's name, or <see langword="null"/> if unavailable.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the user's ID.</returns>
    Task<Guid> GetOrCreateAsync(string externalId, string? email, string? name, CancellationToken ct = default);
}