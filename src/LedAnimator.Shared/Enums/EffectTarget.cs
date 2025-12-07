namespace LedAnimator.Shared.Enums;

/// <summary>
/// Defines whether an effect runs on a device or segment.
/// </summary>
public enum EffectTarget
{
    /// <summary>Effect runs on the entire device</summary>
    Device = 0,

    /// <summary>Effect runs on a specific segment</summary>
    Segment = 1
}
