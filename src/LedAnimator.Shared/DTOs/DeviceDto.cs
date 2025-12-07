using LedAnimator.Shared.Enums;

namespace LedAnimator.Shared.DTOs;

public record DeviceDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string IpAddress { get; init; }
    public int PixelCount { get; init; }
    public RgbConfiguration RgbConfiguration { get; init; }
    public ProtocolType Protocol { get; init; }
    public int Universe { get; init; }
    public int Port { get; init; }
    public bool IsEnabled { get; init; }
    public List<SegmentDto> Segments { get; init; } = [];
}

public record CreateDeviceDto
{
    public required string Name { get; init; }
    public required string IpAddress { get; init; }
    public int PixelCount { get; init; }
    public RgbConfiguration RgbConfiguration { get; init; } = RgbConfiguration.GRB;
    public ProtocolType Protocol { get; init; } = ProtocolType.ArtNet;
    public int Universe { get; init; } = 1;
    public int Port { get; init; } = 6454;
}

public record UpdateDeviceDto
{
    public string? Name { get; init; }
    public string? IpAddress { get; init; }
    public int? PixelCount { get; init; }
    public RgbConfiguration? RgbConfiguration { get; init; }
    public ProtocolType? Protocol { get; init; }
    public int? Universe { get; init; }
    public int? Port { get; init; }
    public bool? IsEnabled { get; init; }
}
