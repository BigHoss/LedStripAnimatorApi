namespace LedAnimator.Shared.DTOs;

/// <summary>
/// Response DTO for animation requests.
/// </summary>
public record AnimationResponse
{
    /// <summary>Whether the animation was successfully started</summary>
    public bool Success { get; init; }

    /// <summary>Message describing the result</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>Unique animation session ID for tracking</summary>
    public Guid? AnimationId { get; init; }

    /// <summary>Device name that received the animation</summary>
    public string? DeviceName { get; init; }

    /// <summary>Effect or playlist name being run</summary>
    public string? AnimationName { get; init; }

    /// <summary>Estimated completion time</summary>
    public DateTime? EstimatedCompletion { get; init; }
}
