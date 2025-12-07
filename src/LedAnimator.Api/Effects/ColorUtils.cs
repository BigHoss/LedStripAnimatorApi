namespace LedAnimator.Api.Effects;

/// <summary>
/// Color utility functions for LED effects.
/// </summary>
public static class ColorUtils
{
    /// <summary>
    /// Parses a hex color string to RGB bytes.
    /// </summary>
    public static (byte R, byte G, byte B, byte W) ParseHexColor(string hex)
    {
        hex = hex.TrimStart('#');

        return hex.Length switch
        {
            6 => (
                Convert.ToByte(hex[..2], 16),
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16),
                (byte)0
            ),
            8 => (
                Convert.ToByte(hex[..2], 16),
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16),
                Convert.ToByte(hex[6..8], 16)
            ),
            _ => (255, 255, 255, 0)
        };
    }

    /// <summary>
    /// Converts HSV to RGB.
    /// </summary>
    public static (byte R, byte G, byte B) HsvToRgb(double h, double s, double v)
    {
        h = h % 360;
        if (h < 0) h += 360;

        var c = v * s;
        var x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        var m = v - c;

        double r, g, b;
        if (h < 60)
        {
            r = c; g = x; b = 0;
        }
        else if (h < 120)
        {
            r = x; g = c; b = 0;
        }
        else if (h < 180)
        {
            r = 0; g = c; b = x;
        }
        else if (h < 240)
        {
            r = 0; g = x; b = c;
        }
        else if (h < 300)
        {
            r = x; g = 0; b = c;
        }
        else
        {
            r = c; g = 0; b = x;
        }

        return (
            (byte)((r + m) * 255),
            (byte)((g + m) * 255),
            (byte)((b + m) * 255)
        );
    }

    /// <summary>
    /// Linear interpolation between two colors.
    /// </summary>
    public static (byte R, byte G, byte B) Lerp(
        (byte R, byte G, byte B) a,
        (byte R, byte G, byte B) b,
        double t)
    {
        t = Math.Clamp(t, 0, 1);
        return (
            (byte)(a.R + (b.R - a.R) * t),
            (byte)(a.G + (b.G - a.G) * t),
            (byte)(a.B + (b.B - a.B) * t)
        );
    }

    /// <summary>
    /// Applies brightness to a color.
    /// </summary>
    public static (byte R, byte G, byte B) ApplyBrightness((byte R, byte G, byte B) color, byte brightness)
    {
        var factor = brightness / 255.0;
        return (
            (byte)(color.R * factor),
            (byte)(color.G * factor),
            (byte)(color.B * factor)
        );
    }

    /// <summary>
    /// Gets rainbow color for position (0-1).
    /// </summary>
    public static (byte R, byte G, byte B) Rainbow(double position)
    {
        return HsvToRgb(position * 360, 1.0, 1.0);
    }
}
