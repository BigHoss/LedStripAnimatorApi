using LedAnimator.Shared.Enums;

namespace LedAnimator.Shared.Models;

/// <summary>
/// Represents a configured LED animation effect.
/// </summary>
public class Effect
{
    public int Id { get; set; }

    /// <summary>Display name for the effect</summary>
    public required string Name { get; set; }

    /// <summary>Type of animation effect</summary>
    public EffectType EffectType { get; set; }

    /// <summary>Whether effect runs on device or segment</summary>
    public EffectTarget Target { get; set; } = EffectTarget.Device;

    /// <summary>Primary color in hex format (#RRGGBB or #RRGGBBWW)</summary>
    public string PrimaryColor { get; set; } = "#FFFFFF";

    /// <summary>Secondary color for multi-color effects</summary>
    public string? SecondaryColor { get; set; }

    /// <summary>Tertiary color for gradient effects</summary>
    public string? TertiaryColor { get; set; }

    /// <summary>Master brightness (0-255)</summary>
    public byte Brightness { get; set; } = 255;

    /// <summary>Effect speed multiplier (0.1 to 10.0)</summary>
    public double Speed { get; set; } = 1.0;

    /// <summary>Effect intensity/density parameter (0-255)</summary>
    public byte Intensity { get; set; } = 128;

    /// <summary>Mirror the effect (start from both ends)</summary>
    public bool Mirror { get; set; }

    /// <summary>Reverse the direction (right to left or outside to center)</summary>
    public bool Reverse { get; set; }

    /// <summary>Effect-specific parameters as JSON</summary>
    public string? CustomParameters { get; set; }

    /// <summary>Description of the effect</summary>
    public string? Description { get; set; }

    /// <summary>Creation timestamp</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Last modification timestamp</summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
