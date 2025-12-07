namespace LedAnimator.Shared.Models;

/// <summary>
/// Represents a logical segment of an LED strip on a device.
/// Segments allow different effects to run on different parts of a strip.
/// </summary>
public class DeviceSegment
{
    public int Id { get; set; }

    /// <summary>Display name for the segment</summary>
    public required string Name { get; set; }

    /// <summary>Parent device ID</summary>
    public int DeviceId { get; set; }

    /// <summary>Parent device reference</summary>
    public WledDevice? Device { get; set; }

    /// <summary>Number of pixels in this segment</summary>
    public int PixelCount { get; set; }

    /// <summary>Starting pixel offset from the beginning of the device strip</summary>
    public int Offset { get; set; }

    /// <summary>Order for chaining segments (lower = first)</summary>
    public int SortOrder { get; set; }

    /// <summary>Whether the segment is enabled</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Creation timestamp</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Last modification timestamp</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
