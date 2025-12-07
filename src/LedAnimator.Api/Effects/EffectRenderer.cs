using LedAnimator.Shared.Enums;
using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Main effect renderer that delegates to specific effect implementations.
/// </summary>
public class EffectRenderer
{
    private readonly Dictionary<EffectType, IEffect> _effects;

    public EffectRenderer()
    {
        _effects = new Dictionary<EffectType, IEffect>
        {
            [EffectType.Off] = new OffEffect(),
            [EffectType.FullOn] = new FullOnEffect(),
            [EffectType.Wipe] = new WipeEffect(),
            [EffectType.WipeReverse] = new WipeReverseEffect(),
            [EffectType.WipeCenter] = new WipeCenterEffect(),
            [EffectType.WipeEdges] = new WipeEdgesEffect(),
            [EffectType.Fade] = new FadeEffect(),
            [EffectType.Breathe] = new BreatheEffect(),
            [EffectType.Rainbow] = new RainbowEffect(),
            [EffectType.RainbowFlow] = new RainbowFlowEffect(),
            [EffectType.Chase] = new ChaseEffect(),
            [EffectType.TheaterChase] = new TheaterChaseEffect(),
            [EffectType.Sparkle] = new SparkleEffect(),
            [EffectType.Fire] = new FireEffect(),
            [EffectType.Comet] = new CometEffect(),
            [EffectType.Gradient] = new GradientEffect(),
            [EffectType.Strobe] = new StrobeEffect(),
            [EffectType.Scanner] = new ScannerEffect(),
            [EffectType.Twinkle] = new TwinkleEffect(),
            [EffectType.Wave] = new WaveEffect()
        };
    }

    /// <summary>
    /// Renders the specified effect.
    /// </summary>
    public byte[] Render(int pixelCount, double progress, Effect effect)
    {
        if (!_effects.TryGetValue(effect.EffectType, out var renderer))
        {
            return new OffEffect().Render(pixelCount, progress, effect);
        }

        var pixels = renderer.Render(pixelCount, progress, effect);

        // Apply mirror if enabled
        if (effect.Mirror)
        {
            pixels = ApplyMirror(pixels, pixelCount);
        }

        // Apply reverse if enabled
        if (effect.Reverse)
        {
            pixels = ApplyReverse(pixels, pixelCount);
        }

        return pixels;
    }

    private static byte[] ApplyMirror(byte[] pixels, int pixelCount)
    {
        var result = new byte[pixelCount * 3];
        var halfCount = pixelCount / 2;

        for (var i = 0; i < halfCount; i++)
        {
            var srcOffset = i * 3;
            var dstOffset1 = i * 3;
            var dstOffset2 = (pixelCount - 1 - i) * 3;

            result[dstOffset1] = pixels[srcOffset];
            result[dstOffset1 + 1] = pixels[srcOffset + 1];
            result[dstOffset1 + 2] = pixels[srcOffset + 2];

            result[dstOffset2] = pixels[srcOffset];
            result[dstOffset2 + 1] = pixels[srcOffset + 1];
            result[dstOffset2 + 2] = pixels[srcOffset + 2];
        }

        // Handle odd pixel count
        if (pixelCount % 2 != 0)
        {
            var midOffset = halfCount * 3;
            result[midOffset] = pixels[midOffset];
            result[midOffset + 1] = pixels[midOffset + 1];
            result[midOffset + 2] = pixels[midOffset + 2];
        }

        return result;
    }

    private static byte[] ApplyReverse(byte[] pixels, int pixelCount)
    {
        var result = new byte[pixelCount * 3];

        for (var i = 0; i < pixelCount; i++)
        {
            var srcOffset = i * 3;
            var dstOffset = (pixelCount - 1 - i) * 3;

            result[dstOffset] = pixels[srcOffset];
            result[dstOffset + 1] = pixels[srcOffset + 1];
            result[dstOffset + 2] = pixels[srcOffset + 2];
        }

        return result;
    }
}
