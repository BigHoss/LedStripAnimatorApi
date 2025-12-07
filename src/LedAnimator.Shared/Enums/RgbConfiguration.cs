namespace LedAnimator.Shared.Enums;

/// <summary>
/// Defines the color channel order for LED strips.
/// Different LED chip types use different byte orders.
/// </summary>
public enum RgbConfiguration
{
    RGB = 0,
    RBG = 1,
    GRB = 2,
    GBR = 3,
    BRG = 4,
    BGR = 5,
    RGBW = 6,
    RBGW = 7,
    GRBW = 8,
    GBRW = 9,
    BRGW = 10,
    BGRW = 11
}
