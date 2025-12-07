using LedAnimator.Api.Services;
using LedAnimator.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LedAnimator.Api.Endpoints;

public static class AnimationEndpoints
{
    public static IEndpointRouteBuilder MapAnimationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/animate")
            .WithTags("Animation")
            .WithOpenApi();

        // Main animation endpoint - the one endpoint as per requirements
        group.MapGet("/", async (
            [FromQuery] int deviceId,
            [FromQuery] int? effectId,
            [FromQuery] int? playlistId,
            [FromQuery] double runtimeInMs,
            [FromQuery] int? segmentId,
            [FromQuery] byte? brightness,
            [FromQuery] double? speed,
            [FromQuery] string? color,
            [FromServices] AnimationService animationService) =>
        {
            var request = new AnimationRequest
            {
                DeviceId = deviceId,
                EffectId = effectId,
                PlaylistId = playlistId,
                RuntimeInMs = runtimeInMs,
                SegmentId = segmentId,
                Brightness = brightness,
                Speed = speed,
                Color = color
            };

            var response = await animationService.StartAnimationAsync(request);

            return response.Success
                ? Results.Ok(response)
                : Results.BadRequest(response);
        })
        .WithName("TriggerAnimation")
        .WithSummary("Trigger an animation on a device")
        .WithDescription("""
            Triggers an LED animation on the specified device.

            Parameters:
            - deviceId (required): The ID of the target WLED device
            - effectId (optional): The ID of the effect to run
            - playlistId (optional): The ID of the playlist to run (takes precedence over effectId)
            - runtimeInMs (required): Duration of the animation in milliseconds
            - segmentId (optional): Target a specific segment instead of the whole device
            - brightness (optional): Override brightness (0-255)
            - speed (optional): Override speed multiplier (0.1-10.0)
            - color (optional): Override primary color (#RRGGBB format)

            Example: /api/animate?deviceId=1&effectId=2&runtimeInMs=5000
            """)
        .Produces<AnimationResponse>()
        .ProducesProblem(400)
        .RequireAuthorization();

        // Stop animation on a device
        group.MapDelete("/{deviceId}", async (
            int deviceId,
            [FromServices] AnimationService animationService) =>
        {
            await animationService.StopDeviceAnimationAsync(deviceId);
            return Results.Ok(new { message = $"Animation stopped on device {deviceId}" });
        })
        .WithName("StopAnimation")
        .WithSummary("Stop animation on a device")
        .RequireAuthorization();

        // Get active animations
        group.MapGet("/active", (
            [FromServices] AnimationService animationService) =>
        {
            var sessions = animationService.GetActiveSessions()
                .Select(s => new
                {
                    s.Id,
                    DeviceId = s.Device.Id,
                    DeviceName = s.Device.Name,
                    EffectName = s.Effect?.Name ?? s.Playlist?.Name,
                    s.RuntimeMs,
                    s.StartedAt,
                    ElapsedMs = (DateTime.UtcNow - s.StartedAt).TotalMilliseconds
                });

            return Results.Ok(sessions);
        })
        .WithName("GetActiveAnimations")
        .WithSummary("Get all active animations")
        .RequireAuthorization();

        return app;
    }
}
