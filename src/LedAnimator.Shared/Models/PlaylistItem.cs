namespace LedAnimator.Shared.Models;

/// <summary>
/// Represents a single item in a playlist with its duration.
/// </summary>
public class PlaylistItem
{
    public int Id { get; set; }

    /// <summary>Parent playlist ID</summary>
    public int PlaylistId { get; set; }

    /// <summary>Parent playlist reference</summary>
    public Playlist? Playlist { get; set; }

    /// <summary>Effect to run</summary>
    public int EffectId { get; set; }

    /// <summary>Effect reference</summary>
    public Effect? Effect { get; set; }

    /// <summary>Duration in milliseconds for this effect</summary>
    public double DurationMs { get; set; }

    /// <summary>Order in the playlist (lower = first)</summary>
    public int SortOrder { get; set; }

    /// <summary>Transition time to next effect in ms</summary>
    public double TransitionMs { get; set; }
}
