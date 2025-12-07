namespace LedAnimator.Shared.DTOs;

public record ApiKeyDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string KeyPrefix { get; init; }
    public bool IsEnabled { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public string Scopes { get; init; } = string.Empty;
    public DateTime? LastUsedAt { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record CreateApiKeyDto
{
    public required string Name { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public string Scopes { get; init; } = "animate";
}

public record ApiKeyCreatedDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    /// <summary>The full API key - only shown once at creation!</summary>
    public required string Key { get; init; }
    public required string KeyPrefix { get; init; }
    public DateTime? ExpiresAt { get; init; }
}
