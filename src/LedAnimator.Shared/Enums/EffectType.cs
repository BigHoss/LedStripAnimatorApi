namespace LedAnimator.Shared.Enums;

/// <summary>
/// Available LED animation effect types.
/// </summary>
public enum EffectType
{
    /// <summary>Turn off all LEDs</summary>
    Off = 0,

    /// <summary>Solid color on all LEDs</summary>
    FullOn = 1,

    /// <summary>Light up LEDs one by one from start to end</summary>
    Wipe = 2,

    /// <summary>Reverse wipe from end to start</summary>
    WipeReverse = 3,

    /// <summary>Color wipe from center outward</summary>
    WipeCenter = 4,

    /// <summary>Color wipe from edges to center</summary>
    WipeEdges = 5,

    /// <summary>Fade all LEDs in/out</summary>
    Fade = 6,

    /// <summary>Breathing effect (smooth fade)</summary>
    Breathe = 7,

    /// <summary>Rainbow cycle across all LEDs</summary>
    Rainbow = 8,

    /// <summary>Moving rainbow effect</summary>
    RainbowFlow = 9,

    /// <summary>Chase effect (running lights)</summary>
    Chase = 10,

    /// <summary>Theater chase pattern</summary>
    TheaterChase = 11,

    /// <summary>Random sparkle effect</summary>
    Sparkle = 12,

    /// <summary>Fire simulation</summary>
    Fire = 13,

    /// <summary>Comet/meteor effect</summary>
    Comet = 14,

    /// <summary>Color transition gradient</summary>
    Gradient = 15,

    /// <summary>Strobe/flash effect</summary>
    Strobe = 16,

    /// <summary>Scanner (back and forth)</summary>
    Scanner = 17,

    /// <summary>Twinkle random LEDs</summary>
    Twinkle = 18,

    /// <summary>Wave pattern</summary>
    Wave = 19
}
