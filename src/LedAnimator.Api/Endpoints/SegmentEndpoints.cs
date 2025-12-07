using LedAnimator.Api.Data;
using LedAnimator.Shared.DTOs;
using LedAnimator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Endpoints;

public static class SegmentEndpoints
{
    public static IEndpointRouteBuilder MapSegmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/segments")
            .WithTags("Segments")
            .WithOpenApi()
            .RequireAuthorization();

        // Get segments for a device
        group.MapGet("/device/{deviceId}", async (
            int deviceId,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var segments = await db.Segments
                .Where(s => s.DeviceId == deviceId)
                .OrderBy(s => s.SortOrder)
                .Select(s => new SegmentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    DeviceId = s.DeviceId,
                    PixelCount = s.PixelCount,
                    Offset = s.Offset,
                    SortOrder = s.SortOrder,
                    IsEnabled = s.IsEnabled
                })
                .ToListAsync();

            return Results.Ok(segments);
        })
        .WithName("GetSegmentsByDevice")
        .WithSummary("Get all segments for a device");

        // Get segment by ID
        group.MapGet("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var segment = await db.Segments.FindAsync(id);
            if (segment == null)
                return Results.NotFound();

            return Results.Ok(new SegmentDto
            {
                Id = segment.Id,
                Name = segment.Name,
                DeviceId = segment.DeviceId,
                PixelCount = segment.PixelCount,
                Offset = segment.Offset,
                SortOrder = segment.SortOrder,
                IsEnabled = segment.IsEnabled
            });
        })
        .WithName("GetSegment")
        .WithSummary("Get a segment by ID");

        // Create segment
        group.MapPost("/", async (
            [FromBody] CreateSegmentDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var device = await db.Devices.FindAsync(dto.DeviceId);
            if (device == null)
                return Results.BadRequest("Device not found");

            var segment = new DeviceSegment
            {
                Name = dto.Name,
                DeviceId = dto.DeviceId,
                PixelCount = dto.PixelCount,
                Offset = dto.Offset,
                SortOrder = dto.SortOrder
            };

            db.Segments.Add(segment);
            await db.SaveChangesAsync();

            return Results.Created($"/api/segments/{segment.Id}", new SegmentDto
            {
                Id = segment.Id,
                Name = segment.Name,
                DeviceId = segment.DeviceId,
                PixelCount = segment.PixelCount,
                Offset = segment.Offset,
                SortOrder = segment.SortOrder,
                IsEnabled = segment.IsEnabled
            });
        })
        .WithName("CreateSegment")
        .WithSummary("Create a new segment");

        // Update segment
        group.MapPut("/{id}", async (
            int id,
            [FromBody] UpdateSegmentDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var segment = await db.Segments.FindAsync(id);
            if (segment == null)
                return Results.NotFound();

            if (dto.Name != null) segment.Name = dto.Name;
            if (dto.PixelCount.HasValue) segment.PixelCount = dto.PixelCount.Value;
            if (dto.Offset.HasValue) segment.Offset = dto.Offset.Value;
            if (dto.SortOrder.HasValue) segment.SortOrder = dto.SortOrder.Value;
            if (dto.IsEnabled.HasValue) segment.IsEnabled = dto.IsEnabled.Value;

            segment.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok();
        })
        .WithName("UpdateSegment")
        .WithSummary("Update a segment");

        // Delete segment
        group.MapDelete("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var segment = await db.Segments.FindAsync(id);
            if (segment == null)
                return Results.NotFound();

            db.Segments.Remove(segment);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteSegment")
        .WithSummary("Delete a segment");

        return app;
    }
}
