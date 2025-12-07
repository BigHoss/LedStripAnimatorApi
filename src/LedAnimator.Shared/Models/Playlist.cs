namespace LedAnimator.Shared.Models;

/// <summary>
/// Represents a playlist of effects that run sequentially.
/// </summary>
public class Playlist
{
    public int Id { get; set; }

    /// <summary>Display name for the playlist</summary>
    public required string Name { get; set; }

    /// <summary>Whether to loop the playlist after completion</summary>
    public bool Loop { get; set; }

    /// <summary>Effect to hold after playlist completes (null = turn off)</summary>
    public int? EndStateEffectId { get; set; }

    /// <summary>End state effect reference</summary>
    public Effect? EndStateEffect { get; set; }

    /// <summary>Items in this playlist</summary>
    public List<PlaylistItem> Items { get; set; } = [];

    /// <summary>Description of the playlist</summary>
    public string? Description { get; set; }

    /// <summary>Creation timestamp</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Last modification timestamp</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
