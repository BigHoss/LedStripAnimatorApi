namespace LedAnimator.Shared.DTOs;

public record PlaylistDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public bool Loop { get; init; }
    public int? EndStateEffectId { get; init; }
    public List<PlaylistItemDto> Items { get; init; } = [];
    public string? Description { get; init; }
    public double TotalDurationMs => Items.Sum(i => i.DurationMs + i.TransitionMs);
}

public record PlaylistItemDto
{
    public int Id { get; init; }
    public int EffectId { get; init; }
    public string? EffectName { get; init; }
    public double DurationMs { get; init; }
    public int SortOrder { get; init; }
    public double TransitionMs { get; init; }
}

public record CreatePlaylistDto
{
    public required string Name { get; init; }
    public bool Loop { get; init; }
    public int? EndStateEffectId { get; init; }
    public List<CreatePlaylistItemDto> Items { get; init; } = [];
    public string? Description { get; init; }
}

public record CreatePlaylistItemDto
{
    public int EffectId { get; init; }
    public double DurationMs { get; init; }
    public int SortOrder { get; init; }
    public double TransitionMs { get; init; }
}

public record UpdatePlaylistDto
{
    public string? Name { get; init; }
    public bool? Loop { get; init; }
    public int? EndStateEffectId { get; init; }
    public string? Description { get; init; }
}
