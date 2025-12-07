using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Rainbow effect - static rainbow across strip.
/// </summary>
public class RainbowEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var pixels = new byte[pixelCount * 3];

        for (var i = 0; i < pixelCount; i++)
        {
            var hue = (double)i / pixelCount;
            var color = ColorUtils.Rainbow(hue);
            color = ColorUtils.ApplyBrightness(color, effect.Brightness);

            var offset = i * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}

/// <summary>
/// Rainbow flow effect - moving rainbow.
/// </summary>
public class RainbowFlowEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var pixels = new byte[pixelCount * 3];
        var offset_hue = progress * effect.Speed;

        for (var i = 0; i < pixelCount; i++)
        {
            var hue = ((double)i / pixelCount + offset_hue) % 1.0;
            var color = ColorUtils.Rainbow(hue);
            color = ColorUtils.ApplyBrightness(color, effect.Brightness);

            var offset = i * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}

/// <summary>
/// Wave effect - sine wave pattern.
/// </summary>
public class WaveEffect : IEffect
{
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(effect.PrimaryColor);
        var pixels = new byte[pixelCount * 3];

        for (var i = 0; i < pixelCount; i++)
        {
            var position = (double)i / pixelCount;
            var wave = (Math.Sin((position + progress * effect.Speed) * Math.PI * 4) + 1) / 2;
            var brightness = (byte)(effect.Brightness * wave);
            var color = ColorUtils.ApplyBrightness((r, g, b), brightness);

            var offset = i * 3;
            pixels[offset] = color.R;
            pixels[offset + 1] = color.G;
            pixels[offset + 2] = color.B;
        }

        return pixels;
    }
}
