namespace LedAnimator.Shared.Enums;

/// <summary>
/// Network protocol type for LED communication.
/// </summary>
public enum ProtocolType
{
    /// <summary>Art-Net DMX over IP protocol</summary>
    ArtNet = 0,

    /// <summary>Streaming ACN (E1.31) protocol</summary>
    SACN = 1
}
