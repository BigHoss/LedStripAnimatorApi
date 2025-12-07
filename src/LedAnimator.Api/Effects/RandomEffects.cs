using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Sparkle effect - random sparkling LEDs.
/// </summary>
public class SparkleEffect : IEffect
{
    private readonly Random _random = new();

    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        // Background color (optional)
        var bgColor = effect.SecondaryColor != null
            ? ColorUtils.ParseHexColor(effect.SecondaryColor)
            : ((byte)0, (byte)0, (byte)0, (byte)0);

        var pixels = new byte[pixelCount * 3];

        // Fill with background
        for (var i = 0; i < pixelCount; i++)
        {
            var offset = i * 3;
            pixels[offset] = bgColor.R;
            pixels[offset + 1] = bgColor.G;
            pixels[offset + 2] = bgColor.B;
        }

        // Add sparkles based on intensity
        var sparkleCount = effect.Intensity / 10;
        // Use progress-based seed for consistency in same frame
        var frameSeed = (int)(progress * 1000 * effect.Speed);
        var frameRandom = new Random(frameSeed);

        for (var i = 0; i < sparkleCount; i++)
        {
            var idx = frameRandom.Next(pixelCount);
            var offset = idx * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}

/// <summary>
/// Twinkle effect - LEDs fade in and out randomly.
/// </summary>
public class TwinkleEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var pixels = new byte[pixelCount * 3];

        // Each pixel has its own phase
        for (var i = 0; i < pixelCount; i++)
        {
            // Create unique phase for each pixel
            var pixelPhase = (i * 0.137 + progress * effect.Speed) % 1.0;
            var twinkle = (Math.Sin(pixelPhase * Math.PI * 2) + 1) / 2;

            // Only some pixels twinkle based on intensity
            var twinkleChance = effect.Intensity / 255.0;
            var seed = i * 1000 + (int)(progress * 100);
            var shouldTwinkle = new Random(seed % 10000).NextDouble() < twinkleChance;

            if (shouldTwinkle)
            {
                var brightness = (byte)(effect.Brightness * twinkle);
                var color = ColorUtils.ApplyBrightness((r, g, b), brightness);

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
/// Fire effect - realistic fire simulation.
/// </summary>
public class FireEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var pixels = new byte[pixelCount * 3];

        // Fire simulation using heat values
        var frameSeed = (int)(progress * 1000 * effect.Speed);
        var random = new Random(frameSeed);

        for (var i = 0; i < pixelCount; i++)
        {
            // Heat value based on position and time
            var baseHeat = 1.0 - (double)i / pixelCount; // Hotter at bottom
            var flicker = random.NextDouble() * 0.4 - 0.2; // Random flicker
            var heat = Math.Clamp(baseHeat + flicker, 0, 1);

            // Map heat to fire colors (black -> red -> orange -> yellow -> white)
            byte r, g, b;
            if (heat < 0.33)
            {
                var t = heat / 0.33;
                r = (byte)(t * 255);
                g = 0;
                b = 0;
            }
            else if (heat < 0.66)
            {
                var t = (heat - 0.33) / 0.33;
                r = 255;
                g = (byte)(t * 154);
                b = 0;
            }
            else
            {
                var t = (heat - 0.66) / 0.34;
                r = 255;
                g = (byte)(154 + t * 101);
                b = (byte)(t * 100);
            }

            // Apply brightness
            var brightness = effect.Brightness / 255.0;
            var offset = i * 3;
            pixels[offset] = (byte)(r * brightness);
            pixels[offset + 1] = (byte)(g * brightness);
            pixels[offset + 2] = (byte)(b * brightness);
        }

        return pixels;
    }
}
