using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TimeStack.Infrastructure.Identity;

namespace TimeStack.Infrastructure.Persistence;

/// <summary>
/// Provides database access for TimeStack data and ASP.NET Core Identity.
/// </summary>
/// <remarks>
/// Enforces a unique index on <c>ApplicationUser.ExternalId</c>. Entity <c>DbSet</c> properties live in the generated
/// <c>TimeStackDbContext.DbSets.g.cs</c>; their mappings are the generated <c>IEntityTypeConfiguration</c> classes in
/// <c>Persistence/Configurations</c>, applied below. Regenerate both with <c>Templates/Persistence.tt</c>.
/// </remarks>
/// <param name="options">The options used to configure the context.</param>
public partial class TimeStackDbContext(DbContextOptions<TimeStackDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>().HasIndex(u => u.ExternalId).IsUnique();

        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(TimeStackDbContext).Assembly);
    }
}