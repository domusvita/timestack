using Microsoft.AspNetCore.Identity;

namespace TimeStack.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser() => Id = Guid.CreateVersion7();

    public string ExternalId { get; set; } = string.Empty;

    public string? DisplayName { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}