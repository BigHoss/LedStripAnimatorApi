using LedAnimator.Api.Effects;
using LedAnimator.Shared.Enums;
using LedAnimator.Shared.Models;
using Xunit;

namespace LedAnimator.Tests.Effects;

public class EffectRendererTests
{
    private readonly EffectRenderer _renderer = new();

    [Fact]
    public void OffEffect_ReturnsAllZeros()
    {
        var effect = new Effect
        {
            Name = "Off",
            EffectType = EffectType.Off
        };

        var pixels = _renderer.Render(10, 0.5, effect);

        Assert.Equal(30, pixels.Length); // 10 pixels * 3 bytes
        Assert.All(pixels, b => Assert.Equal(0, b));
    }

    [Fact]
    public void FullOnEffect_ReturnsCorrectColor()
    {
        var effect = new Effect
        {
            Name = "Full Red",
            EffectType = EffectType.FullOn,
            PrimaryColor = "#FF0000",
            Brightness = 255
        };

        var pixels = _renderer.Render(10, 0.5, effect);

        Assert.Equal(30, pixels.Length);
        for (var i = 0; i < 10; i++)
        {
            Assert.Equal(255, pixels[i * 3]);     // R
            Assert.Equal(0, pixels[i * 3 + 1]);   // G
            Assert.Equal(0, pixels[i * 3 + 2]);   // B
        }
    }

    [Fact]
    public void WipeEffect_PartialProgress_LightsCorrectPixels()
    {
        var effect = new Effect
        {
            Name = "Wipe",
            EffectType = EffectType.Wipe,
            PrimaryColor = "#FFFFFF",
            Brightness = 255
        };

        // 50% progress on 10 pixels = 5 lit
        var pixels = _renderer.Render(10, 0.5, effect);

        // First 5 pixels should be lit
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(255, pixels[i * 3]);
        }

        // Last 5 should be off
        for (var i = 5; i < 10; i++)
        {
            Assert.Equal(0, pixels[i * 3]);
        }
    }

    [Fact]
    public void Effect_WithMirror_MirrorsCorrectly()
    {
        var effect = new Effect
        {
            Name = "Wipe Mirror",
            EffectType = EffectType.Wipe,
            PrimaryColor = "#FFFFFF",
            Brightness = 255,
            Mirror = true
        };

        var pixels = _renderer.Render(10, 0.3, effect);

        // With mirror, effect should be symmetric
        Assert.Equal(pixels[0], pixels[9 * 3]);
        Assert.Equal(pixels[1 * 3], pixels[8 * 3]);
    }

    [Fact]
    public void Effect_WithReverse_ReversesCorrectly()
    {
        var effect = new Effect
        {
            Name = "Wipe",
            EffectType = EffectType.Wipe,
            PrimaryColor = "#FFFFFF",
            Brightness = 255
        };

        var normalPixels = _renderer.Render(10, 0.5, effect);

        effect.Reverse = true;
        var reversedPixels = _renderer.Render(10, 0.5, effect);

        // Reversed should have lit pixels at the end
        Assert.Equal(normalPixels[0], reversedPixels[9 * 3]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.25)]
    [InlineData(0.5)]
    [InlineData(0.75)]
    [InlineData(1.0)]
    public void RainbowEffect_ProducesValidColors(double progress)
    {
        var effect = new Effect
        {
            Name = "Rainbow",
            EffectType = EffectType.Rainbow,
            Brightness = 255
        };

        var pixels = _renderer.Render(10, progress, effect);

        Assert.Equal(30, pixels.Length);
        // All values should be valid bytes (0-255)
        Assert.All(pixels, b => Assert.InRange(b, 0, 255));
    }

    [Fact]
    public void BrightnessAffectsOutput()
    {
        var fullBright = new Effect
        {
            Name = "Full",
            EffectType = EffectType.FullOn,
            PrimaryColor = "#FFFFFF",
            Brightness = 255
        };

        var halfBright = new Effect
        {
            Name = "Half",
            EffectType = EffectType.FullOn,
            PrimaryColor = "#FFFFFF",
            Brightness = 128
        };

        var fullPixels = _renderer.Render(1, 0, fullBright);
        var halfPixels = _renderer.Render(1, 0, halfBright);

        Assert.True(fullPixels[0] > halfPixels[0]);
    }
}
