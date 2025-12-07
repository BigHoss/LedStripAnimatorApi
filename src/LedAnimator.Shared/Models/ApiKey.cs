namespace LedAnimator.Shared.Models;

/// <summary>
/// Represents an API key for authentication.
/// </summary>
public class ApiKey
{
    public int Id { get; set; }

    /// <summary>Display name for the API key</summary>
    public required string Name { get; set; }

    /// <summary>The hashed API key value</summary>
    public required string KeyHash { get; set; }

    /// <summary>First 8 characters of the key for identification</summary>
    public required string KeyPrefix { get; set; }

    /// <summary>User who owns this key</summary>
    public required string UserId { get; set; }

    /// <summary>Whether the key is active</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Optional expiration date</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Scopes/permissions for this key (comma-separated)</summary>
    public string Scopes { get; set; } = "animate";

    /// <summary>Last time this key was used</summary>
    public DateTime? LastUsedAt { get; set; }

    /// <summary>Creation timestamp</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
