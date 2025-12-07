using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Wipe effect - light up LEDs one by one from start.
/// </summary>
public class WipeEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var litPixels = (int)(progress * pixelCount);
        var pixels = new byte[pixelCount * 3];

        for (var i = 0; i < litPixels && i < pixelCount; i++)
        {
            var offset = i * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}

/// <summary>
/// Wipe reverse effect - light up LEDs from end to start.
/// </summary>
public class WipeReverseEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var litPixels = (int)(progress * pixelCount);
        var pixels = new byte[pixelCount * 3];

        for (var i = 0; i < litPixels && i < pixelCount; i++)
        {
            var offset = (pixelCount - 1 - i) * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}

/// <summary>
/// Wipe center effect - light up from center outward.
/// </summary>
public class WipeCenterEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var center = pixelCount / 2;
        var spread = (int)(progress * center);
        var pixels = new byte[pixelCount * 3];

        for (var i = -spread; i <= spread; i++)
        {
            var idx = center + i;
            if (idx >= 0 && idx < pixelCount)
            {
                var offset = idx * 3;
                pixels[offset] = color.R;
                pixels[offset + 1] = color.G;
                pixels[offset + 2] = color.B;
            }
        }

        return pixels;
    }
}

/// <summary>
/// Wipe edges effect - light up from both edges toward center.
/// </summary>
public class WipeEdgesEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var litFromEach = (int)(progress * (pixelCount / 2.0));
        var pixels = new byte[pixelCount * 3];

        // From start
        for (var i = 0; i < litFromEach && i < pixelCount; i++)
        {
            var offset = i * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        // From end
        for (var i = 0; i < litFromEach && i < pixelCount; i++)
        {
            var offset = (pixelCount - 1 - i) * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}
