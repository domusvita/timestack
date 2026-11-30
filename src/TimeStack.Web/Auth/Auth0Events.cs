using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using TimeStack.Application.Common.Abstractions;

namespace TimeStack.Web.Auth;

/// <summary>
/// Provides event handlers for Auth0 authentication.
/// </summary>
/// <remarks>
/// The token validation handler provisions a local user and adds the local user ID claim. Validation fails if the
/// subject claim is missing.
/// </remarks>
public static class Auth0Events
{
    /// <summary>
    /// Ensures a local user exists for the validated principal and adds the local user ID claim.
    /// </summary>
    /// <remarks>Fails validation if the subject claim is missing.</remarks>
    /// <param name="context">The validated token context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task OnTokenValidated(TokenValidatedContext context)
    {
        var principal = context.Principal!;
        var sub = principal.FindFirstValue(ClaimTypes.NameIdentifier);

        if (sub is null)
        {
            context.Fail("Missing subject claim.");
            return;
        }

        var provisioner = context.HttpContext.RequestServices.GetRequiredService<IUserProvisioner>();
        var id = await provisioner.GetOrCreateAsync
        (
            sub,
            principal.FindFirstValue(ClaimTypes.Email),
            principal.FindFirstValue("name"),
            context.HttpContext.RequestAborted
        );

        ((ClaimsIdentity)principal.Identity!).AddClaim(new Claim(AppClaimTypes.LocalUserId, id.ToString()));

        var identity = (ClaimsIdentity)principal.Identity!;
        foreach (var role in principal.FindAll(AppClaimTypes.Roles).Select(c => c.Value).ToList())
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, role));
        }
    }
}