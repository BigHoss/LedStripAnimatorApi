using System.ComponentModel.DataAnnotations;

namespace LedAnimator.Shared.DTOs;

/// <summary>
/// Request DTO for triggering an animation on a device.
/// All parameters are passed as query parameters.
/// </summary>
public record AnimationRequest
{
    /// <summary>Target device ID (required)</summary>
    [Required]
    public int DeviceId { get; init; }

    /// <summary>Optional effect ID to run</summary>
    public int? EffectId { get; init; }

    /// <summary>Optional playlist ID to run</summary>
    public int? PlaylistId { get; init; }

    /// <summary>Runtime duration in milliseconds</summary>
    [Required]
    [Range(0.1, 86400000)] // Max 24 hours
    public double RuntimeInMs { get; init; }

    /// <summary>Optional segment ID (if not specified, runs on whole device)</summary>
    public int? SegmentId { get; init; }

    /// <summary>Optional brightness override (0-255)</summary>
    [Range(0, 255)]
    public byte? Brightness { get; init; }

    /// <summary>Optional speed override (0.1 to 10.0)</summary>
    [Range(0.1, 10.0)]
    public double? Speed { get; init; }

    /// <summary>Optional primary color override (#RRGGBB)</summary>
    public string? Color { get; init; }
}
