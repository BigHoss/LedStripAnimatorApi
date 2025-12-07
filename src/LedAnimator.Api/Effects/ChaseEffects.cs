using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Chase effect - running light pattern.
/// </summary>
public class ChaseEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var chaseWidth = Math.Max(1, effect.Intensity / 25); // 1-10 pixels
        var position = (int)(progress * (pixelCount + chaseWidth) * effect.Speed) % pixelCount;

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < chaseWidth; i++)
        {
            var idx = (position + i) % pixelCount;
            var fade = 1.0 - (double)i / chaseWidth;

            var offset = idx * 3;
            pixels[offset] = (byte)(color.R * fade);
            pixels[offset + 1] = (byte)(color.G * fade);
            pixels[offset + 2] = (byte)(color.B * fade);
        }

        return pixels;
    }
}

/// <summary>
/// Theater chase effect - classic theater marquee pattern.
/// </summary>
public class TheaterChaseEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var step = (int)(progress * pixelCount * effect.Speed) % 3;

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
        {
            if ((i + step) % 3 == 0)
            {
                var offset = i * 3;
                pixels[offset] = color.R;
                pixels[offset + 1] = color.G;
                pixels[offset + 2] = color.B;
            }
        }

        return pixels;
    }
}

/// <summary>
/// Scanner effect - Larson scanner (KITT/Cylon).
/// </summary>
public class ScannerEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        // Ping-pong motion
        var cycleProgress = (progress * effect.Speed * 2) % 2;
        var position = cycleProgress <= 1
            ? cycleProgress * (pixelCount - 1)
            : (2 - cycleProgress) * (pixelCount - 1);

        var tailLength = Math.Max(1, effect.Intensity / 20); // 1-12 pixels

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
        {
            var distance = Math.Abs(i - position);
            if (distance < tailLength)
            {
                var fade = 1.0 - distance / tailLength;
                var offset = i * 3;
                pixels[offset] = (byte)(color.R * fade);
                pixels[offset + 1] = (byte)(color.G * fade);
                pixels[offset + 2] = (byte)(color.B * fade);
            }
        }

        return pixels;
    }
}

/// <summary>
/// Comet effect - comet with tail.
/// </summary>
public class CometEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var tailLength = Math.Max(3, effect.Intensity / 8); // 3-32 pixels
        var position = (int)(progress * (pixelCount + tailLength) * effect.Speed) % (pixelCount + tailLength);

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < tailLength; i++)
        {
            var idx = position - i;
            if (idx >= 0 && idx < pixelCount)
            {
                var fade = 1.0 - (double)i / tailLength;
                fade = fade * fade; // Exponential falloff

                var offset = idx * 3;
                pixels[offset] = (byte)(color.R * fade);
                pixels[offset + 1] = (byte)(color.G * fade);
                pixels[offset + 2] = (byte)(color.B * fade);
            }
        }

        return pixels;
    }
}
