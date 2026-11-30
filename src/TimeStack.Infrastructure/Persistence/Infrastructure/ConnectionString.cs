namespace TimeStack.Infrastructure.Persistence.Infrastructure;

/// <summary>
/// Represents an immutable database connection string value for TimeStack.
/// </summary>
/// <remarks>
/// Use the `TimeStackDb` configuration key to bind this value. The type can be implicitly converted to `string`.
/// </remarks>
/// <param name="value">Connection string text.</param>
public sealed class ConnectionString(string value)
{
    /// <summary>
    /// Represents the configuration settings key for TimeStackDb.
    /// </summary>
    public const string SettingsKey = "TimeStackDb";

    /// <summary>
    /// Gets the value.
    /// </summary>
    public string Value { get; } = value;

    /// <summary>
    /// Converts a <see cref="ConnectionString"/> to its underlying string representation.
    /// </summary>
    /// <param name="connectionString">The connection string instance to convert.</param>
    public static implicit operator string(ConnectionString connectionString) => connectionString.Value;
}