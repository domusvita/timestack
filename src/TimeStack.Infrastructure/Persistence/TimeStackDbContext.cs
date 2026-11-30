using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TimeStack.Infrastructure.Identity;

namespace TimeStack.Infrastructure.Persistence;

/// <summary>
/// Provides database access for TimeStack data and ASP.NET Core Identity.
/// </summary>
/// <remarks>Enforces a unique index on <c>ApplicationUser.ExternalId</c>.</remarks>
/// <param name="options">The options used to configure the context.</param>
public class TimeStackDbContext(DbContextOptions<TimeStackDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>().HasIndex(u => u.ExternalId).IsUnique();

        base.OnModelCreating(builder);
    }
}