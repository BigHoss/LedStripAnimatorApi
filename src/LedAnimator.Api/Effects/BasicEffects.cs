using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Off effect - all LEDs off.
/// </summary>
public class OffEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        return new byte[pixelCount * 3];
    }
}

/// <summary>
/// Full on effect - solid color on all LEDs.
/// </summary>
public class FullOnEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color = ColorUtils.ApplyBrightness((r, g, b), effect.Brightness);

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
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
/// Fade effect - fade all LEDs from off to on.
/// </summary>
public class FadeEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var brightness = (byte)(effect.Brightness * progress);
        var color = ColorUtils.ApplyBrightness((r, g, b), brightness);

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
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
/// Breathe effect - smooth sine wave breathing.
/// </summary>
public class BreatheEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);

        // Sine wave for smooth breathing
        var breathe = (Math.Sin(progress * Math.PI * 2 * effect.Speed) + 1) / 2;
        var brightness = (byte)(effect.Brightness * breathe);
        var color = ColorUtils.ApplyBrightness((r, g, b), brightness);

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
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
/// Strobe effect - flashing on/off.
/// </summary>
public class StrobeEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);

        // Flash based on intensity (higher = faster)
        var cycleCount = effect.Intensity / 10.0 * effect.Speed;
        var isOn = Math.Floor(progress * cycleCount * 2) % 2 == 0;

        var color = isOn
            ? ColorUtils.ApplyBrightness((r, g, b), effect.Brightness)
            : ((byte)0, (byte)0, (byte)0);

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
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
/// Gradient effect - color gradient across strip.
/// </summary>
public class GradientEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r1, g1, b1, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var color1 = (r1, g1, b1);

        var color2 = effect.SecondaryColor != null
            ? (ColorUtils.ParseHexColor(effect.SecondaryColor).R,
               ColorUtils.ParseHexColor(effect.SecondaryColor).G,
               ColorUtils.ParseHexColor(effect.SecondaryColor).B)
            : ((byte)0, (byte)0, (byte)0);

        var pixels = new byte[pixelCount * 3];
        for (var i = 0; i < pixelCount; i++)
        {
            var t = (double)i / (pixelCount - 1);
            // Add movement based on progress
            t = (t + progress * effect.Speed) % 1.0;

            var color = ColorUtils.Lerp(color1, color2, t);
            color = ColorUtils.ApplyBrightness(color, effect.Brightness);

            var offset = i * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}
