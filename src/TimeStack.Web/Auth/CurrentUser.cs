using System.Security.Claims;
using TimeStack.Application.Common.Abstractions;

namespace TimeStack.Web.Auth;

/// <summary>
/// Represents the current authenticated user resolved from the HTTP context.
/// </summary>
/// <remarks>
/// Reads the user identifier from the NameIdentifier claim and returns null when the claim is missing or not a valid
/// GUID.
/// </remarks>
/// <param name="accessor">Provides access to the current HTTP context used to read user claims.</param>
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    /// <inheritdoc/>
    public Guid? UserId => ParseGuid(AppClaimTypes.LocalUserId);

    /// <summary>
    /// Parses the value of the specified user claim as a Guid.
    /// </summary>
    /// <param name="claimType">The claim type used to locate the claim value.</param>
    /// <returns>A Guid value when the claim exists and contains a valid GUID; otherwise, null.</returns>
    private Guid? ParseGuid(string claimType)
    {
        var userIdClaim = accessor.HttpContext?.User.FindFirst(claimType)?.Value;
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        return null;
    }
}