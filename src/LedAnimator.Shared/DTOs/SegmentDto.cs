namespace LedAnimator.Shared.DTOs;

public record SegmentDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public int DeviceId { get; init; }
    public int PixelCount { get; init; }
    public int Offset { get; init; }
    public int SortOrder { get; init; }
    public bool IsEnabled { get; init; }
}

public record CreateSegmentDto
{
    public required string Name { get; init; }
    public int DeviceId { get; init; }
    public int PixelCount { get; init; }
    public int Offset { get; init; }
    public int SortOrder { get; init; }
}

public record UpdateSegmentDto
{
    public string? Name { get; init; }
    public int? PixelCount { get; init; }
    public int? Offset { get; init; }
    public int? SortOrder { get; init; }
    public bool? IsEnabled { get; init; }
}
