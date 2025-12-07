using LedAnimator.Shared.Enums;

namespace LedAnimator.Shared.Models;

/// <summary>
/// Represents a WLED-compatible LED controller device.
/// </summary>
public class WledDevice
{
    public int Id { get; set; }

    /// <summary>Display name for the device</summary>
    public required string Name { get; set; }

    /// <summary>IP address of the WLED device</summary>
    public required string IpAddress { get; set; }

    /// <summary>Total number of LEDs connected to this device</summary>
    public int PixelCount { get; set; }

    /// <summary>Color channel byte order</summary>
    public RgbConfiguration RgbConfiguration { get; set; } = RgbConfiguration.GRB;

    /// <summary>Communication protocol (Art-Net or sACN)</summary>
    public ProtocolType Protocol { get; set; } = ProtocolType.ArtNet;

    /// <summary>Art-Net universe (0-32767) or sACN universe (1-63999)</summary>
    public int Universe { get; set; } = 1;

    /// <summary>Art-Net port (default 6454)</summary>
    public int Port { get; set; } = 6454;

    /// <summary>Whether the device is enabled for animation</summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>Segments defined for this device</summary>
    public List<DeviceSegment> Segments { get; set; } = [];

    /// <summary>Creation timestamp</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Last modification timestamp</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
