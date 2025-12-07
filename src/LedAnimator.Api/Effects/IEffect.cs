using LedAnimator.Shared.Models;

namespace LedAnimator.Api.Effects;

/// <summary>
/// Interface for LED animation effects.
/// </summary>
public interface IEffect
{
    /// <summary>
    /// Renders the effect for the given progress.
    /// </summary>
    /// <param name="pixelCount">Number of pixels to render</param>
    /// <param name="progress">Animation progress (0.0 to 1.0)</param>
    /// <param name="effect">Effect configuration</param>
    /// <returns>RGB pixel data</returns>
    byte[] Render(int pixelCount, double progress, Effect effect);
}
