using LedAnimator.Api.Effects;
using Xunit;

namespace LedAnimator.Tests.Effects;

public class ColorUtilsTests
{
    [Theory]
    [InlineData("#FF0000", 255, 0, 0)]
    [InlineData("#00FF00", 0, 255, 0)]
    [InlineData("#0000FF", 0, 0, 255)]
    [InlineData("#FFFFFF", 255, 255, 255)]
    [InlineData("#000000", 0, 0, 0)]
    [InlineData("FF0000", 255, 0, 0)] // Without hash
    public void ParseHexColor_ParsesCorrectly(string hex, byte expectedR, byte expectedG, byte expectedB)
    {
        var (r, g, b, _) = ColorUtils.ParseHexColor(hex);

        Assert.Equal(expectedR, r);
        Assert.Equal(expectedG, g);
        Assert.Equal(expectedB, b);
    }

    [Fact]
    public void ParseHexColor_WithAlpha_ParsesCorrectly()
    {
        var (r, g, b, w) = ColorUtils.ParseHexColor("#FF00FF80");

        Assert.Equal(255, r);
        Assert.Equal(0, g);
        Assert.Equal(255, b);
        Assert.Equal(128, w);
    }

    [Theory]
    [InlineData(0, 1, 1, 255, 0, 0)]      // Red
    [InlineData(120, 1, 1, 0, 255, 0)]    // Green
    [InlineData(240, 1, 1, 0, 0, 255)]    // Blue
    [InlineData(0, 0, 1, 255, 255, 255)]  // White (no saturation)
    [InlineData(0, 1, 0, 0, 0, 0)]        // Black (no value)
    public void HsvToRgb_ConvertsCorrectly(double h, double s, double v, byte expectedR, byte expectedG, byte expectedB)
    {
        var (r, g, b) = ColorUtils.HsvToRgb(h, s, v);

        Assert.Equal(expectedR, r);
        Assert.Equal(expectedG, g);
        Assert.Equal(expectedB, b);
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]     // Start
    [InlineData(255, 255, 255, 1)] // End
    public void Lerp_InterpolatesCorrectly(byte expectedR, byte expectedG, byte expectedB, double t)
    {
        var a = ((byte)0, (byte)0, (byte)0);
        var b = ((byte)255, (byte)255, (byte)255);

        var result = ColorUtils.Lerp(a, b, t);

        Assert.Equal(expectedR, result.R);
        Assert.Equal(expectedG, result.G);
        Assert.Equal(expectedB, result.B);
    }

    [Fact]
    public void ApplyBrightness_ScalesCorrectly()
    {
        var color = ((byte)255, (byte)255, (byte)255);

        var half = ColorUtils.ApplyBrightness(color, 128);
        var full = ColorUtils.ApplyBrightness(color, 255);
        var zero = ColorUtils.ApplyBrightness(color, 0);

        Assert.True(half.R < full.R);
        Assert.True(half.R > zero.R);
        Assert.Equal(0, zero.R);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.25)]
    [InlineData(0.5)]
    [InlineData(0.75)]
    [InlineData(1.0)]
    public void Rainbow_ProducesValidColors(double position)
    {
        var (r, g, b) = ColorUtils.Rainbow(position);

        Assert.InRange(r, 0, 255);
        Assert.InRange(g, 0, 255);
        Assert.InRange(b, 0, 255);
    }
}
