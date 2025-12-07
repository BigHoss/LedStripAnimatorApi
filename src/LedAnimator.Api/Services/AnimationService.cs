using System.Collections.Concurrent;
using LedAnimator.Api.ArtNet;
using LedAnimator.Api.Data;
using LedAnimator.Api.Effects;
using LedAnimator.Shared.DTOs;
using LedAnimator.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Services;

/// <summary>
/// Manages LED animations across devices.
/// </summary>
public class AnimationService : IDisposable
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly LedSender _ledSender;
    private readonly EffectRenderer _effectRenderer;
    private readonly ILogger<AnimationService> _logger;
    private readonly ConcurrentDictionary<Guid, AnimationSession> _activeSessions = new();
    private readonly ConcurrentDictionary<int, CancellationTokenSource> _deviceCancellations = new();
    private bool _disposed;

    public AnimationService(
        IServiceScopeFactory scopeFactory,
        LedSender ledSender,
        ILogger<AnimationService> logger)
    {
        _scopeFactory = scopeFactory;
        _ledSender = ledSender;
        _effectRenderer = new EffectRenderer();
        _logger = logger;
    }

    /// <summary>
    /// Starts an animation on a device.
    /// </summary>
    public async Task<AnimationResponse> StartAnimationAsync(AnimationRequest request)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LedAnimatorDbContext>();

        // Get device
        var device = await db.Devices
            .Include(d => d.Segments)
            .FirstOrDefaultAsync(d => d.Id == request.DeviceId);

        if (device == null)
        {
            return new AnimationResponse
            {
                Success = false,
                Message = $"Device with ID {request.DeviceId} not found"
            };
        }

        if (!device.IsEnabled)
        {
            return new AnimationResponse
            {
                Success = false,
                Message = $"Device '{device.Name}' is disabled"
            };
        }

        // Determine what to run
        Effect? effect = null;
        Playlist? playlist = null;
        string animationName;

        if (request.PlaylistId.HasValue)
        {
            playlist = await db.Playlists
                .Include(p => p.Items)
                    .ThenInclude(i => i.Effect)
                .Include(p => p.EndStateEffect)
                .FirstOrDefaultAsync(p => p.Id == request.PlaylistId.Value);

            if (playlist == null)
            {
                return new AnimationResponse
                {
                    Success = false,
                    Message = $"Playlist with ID {request.PlaylistId} not found"
                };
            }

            animationName = playlist.Name;
        }
        else if (request.EffectId.HasValue)
        {
            effect = await db.Effects.FindAsync(request.EffectId.Value);

            if (effect == null)
            {
                return new AnimationResponse
                {
                    Success = false,
                    Message = $"Effect with ID {request.EffectId} not found"
                };
            }

            animationName = effect.Name;
        }
        else
        {
            return new AnimationResponse
            {
                Success = false,
                Message = "Either EffectId or PlaylistId must be specified"
            };
        }

        // Cancel any existing animation on this device
        await StopDeviceAnimationAsync(device.Id);

        // Apply overrides
        if (effect != null)
        {
            effect = ApplyOverrides(effect, request);
        }

        // Create new session
        var animationId = Guid.NewGuid();
        var cts = new CancellationTokenSource();
        _deviceCancellations[device.Id] = cts;

        var session = new AnimationSession
        {
            Id = animationId,
            Device = device,
            Effect = effect,
            Playlist = playlist,
            RuntimeMs = request.RuntimeInMs,
            SegmentId = request.SegmentId,
            StartedAt = DateTime.UtcNow
        };

        _activeSessions[animationId] = session;

        // Start animation in background
        _ = RunAnimationAsync(session, cts.Token);

        var estimatedCompletion = DateTime.UtcNow.AddMilliseconds(request.RuntimeInMs);

        _logger.LogInformation(
            "Started animation {AnimationId} on device {DeviceName}: {AnimationName}",
            animationId, device.Name, animationName);

        return new AnimationResponse
        {
            Success = true,
            Message = "Animation started",
            AnimationId = animationId,
            DeviceName = device.Name,
            AnimationName = animationName,
            EstimatedCompletion = estimatedCompletion
        };
    }

    private Effect ApplyOverrides(Effect effect, AnimationRequest request)
    {
        // Clone the effect with overrides
        return new Effect
        {
            Id = effect.Id,
            Name = effect.Name,
            EffectType = effect.EffectType,
            Target = effect.Target,
            PrimaryColor = request.Color ?? effect.PrimaryColor,
            SecondaryColor = effect.SecondaryColor,
            TertiaryColor = effect.TertiaryColor,
            Brightness = request.Brightness ?? effect.Brightness,
            Speed = request.Speed ?? effect.Speed,
            Intensity = effect.Intensity,
            Mirror = effect.Mirror,
            Reverse = effect.Reverse,
            CustomParameters = effect.CustomParameters
        };
    }

    private async Task RunAnimationAsync(AnimationSession session, CancellationToken ct)
    {
        var startTime = DateTime.UtcNow;
        var frameInterval = TimeSpan.FromMilliseconds(16); // ~60 FPS

        try
        {
            if (session.Playlist != null)
            {
                await RunPlaylistAsync(session, ct);
            }
            else if (session.Effect != null)
            {
                await RunEffectAsync(session, session.Effect, session.RuntimeMs, ct);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Animation {AnimationId} cancelled", session.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running animation {AnimationId}", session.Id);
        }
        finally
        {
            _activeSessions.TryRemove(session.Id, out _);
            _logger.LogInformation("Animation {AnimationId} completed", session.Id);
        }
    }

    private async Task RunPlaylistAsync(AnimationSession session, CancellationToken ct)
    {
        var playlist = session.Playlist!;
        var orderedItems = playlist.Items.OrderBy(i => i.SortOrder).ToList();

        do
        {
            foreach (var item in orderedItems)
            {
                if (ct.IsCancellationRequested) return;

                if (item.Effect != null)
                {
                    await RunEffectAsync(session, item.Effect, item.DurationMs, ct);

                    // Handle transition
                    if (item.TransitionMs > 0)
                    {
                        await Task.Delay((int)item.TransitionMs, ct);
                    }
                }
            }
        } while (playlist.Loop && !ct.IsCancellationRequested);

        // Apply end state effect if specified
        if (!ct.IsCancellationRequested && playlist.EndStateEffect != null)
        {
            // Run end state effect indefinitely until cancelled
            await RunEffectAsync(session, playlist.EndStateEffect, double.MaxValue, ct);
        }
    }

    private async Task RunEffectAsync(
        AnimationSession session,
        Effect effect,
        double durationMs,
        CancellationToken ct)
    {
        var startTime = DateTime.UtcNow;
        var frameInterval = TimeSpan.FromMilliseconds(16);

        while (!ct.IsCancellationRequested)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            if (elapsed >= durationMs) break;

            var progress = Math.Clamp(elapsed / durationMs, 0, 1);

            // Determine pixel count (segment or full device)
            int pixelCount;
            int offset = 0;

            if (session.SegmentId.HasValue)
            {
                var segment = session.Device.Segments.FirstOrDefault(s => s.Id == session.SegmentId.Value);
                if (segment != null)
                {
                    pixelCount = segment.PixelCount;
                    offset = segment.Offset;
                }
                else
                {
                    pixelCount = session.Device.PixelCount;
                }
            }
            else
            {
                pixelCount = session.Device.PixelCount;
            }

            // Render frame
            var pixels = _effectRenderer.Render(pixelCount, progress, effect);

            // If rendering a segment, embed in full device buffer
            if (offset > 0 || pixelCount < session.Device.PixelCount)
            {
                var fullBuffer = new byte[session.Device.PixelCount * 3];
                Array.Copy(pixels, 0, fullBuffer, offset * 3, pixels.Length);
                pixels = fullBuffer;
            }

            // Send to device
            await _ledSender.SendAsync(session.Device, pixels);

            // Wait for next frame
            var frameEnd = DateTime.UtcNow;
            var frameTime = frameEnd - startTime.AddMilliseconds(elapsed);
            var sleepTime = frameInterval - frameTime;
            if (sleepTime > TimeSpan.Zero)
            {
                await Task.Delay(sleepTime, ct);
            }
        }
    }

    /// <summary>
    /// Stops animation on a specific device.
    /// </summary>
    public async Task StopDeviceAnimationAsync(int deviceId)
    {
        if (_deviceCancellations.TryRemove(deviceId, out var cts))
        {
            await cts.CancelAsync();
            cts.Dispose();
        }
    }

    /// <summary>
    /// Stops all active animations.
    /// </summary>
    public async Task StopAllAnimationsAsync()
    {
        foreach (var kvp in _deviceCancellations)
        {
            await kvp.Value.CancelAsync();
            kvp.Value.Dispose();
        }
        _deviceCancellations.Clear();
    }

    /// <summary>
    /// Gets all active animation sessions.
    /// </summary>
    public IEnumerable<AnimationSession> GetActiveSessions() => _activeSessions.Values;

    public void Dispose()
    {
        if (_disposed) return;

        foreach (var cts in _deviceCancellations.Values)
        {
            cts.Cancel();
            cts.Dispose();
        }

        _ledSender.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Represents an active animation session.
/// </summary>
public class AnimationSession
{
    public Guid Id { get; init; }
    public required WledDevice Device { get; init; }
    public Effect? Effect { get; init; }
    public Playlist? Playlist { get; init; }
    public double RuntimeMs { get; init; }
    public int? SegmentId { get; init; }
    public DateTime StartedAt { get; init; }
}
