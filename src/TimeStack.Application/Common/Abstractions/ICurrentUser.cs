namespace TimeStack.Application.Common.Abstractions;

/// <summary>
/// Represents the currently authenticated user in the execution context.
/// </summary>
public interface ICurrentUser
{
    /// <summary>
    /// Gets the unique identifier of the user.
    /// </summary>
    Guid? UserId { get; }
}