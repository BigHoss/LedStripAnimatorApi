using LedAnimator.Api.Data;
using LedAnimator.Shared.DTOs;
using LedAnimator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Endpoints;

public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/devices")
            .WithTags("Devices")
            .WithOpenApi()
            .RequireAuthorization();

        // Get all devices
        group.MapGet("/", async ([FromServices] LedAnimatorDbContext db) =>
        {
            var devices = await db.Devices
                .Include(d => d.Segments.OrderBy(s => s.SortOrder))
                .OrderBy(d => d.Name)
                .Select(d => new DeviceDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    IpAddress = d.IpAddress,
                    PixelCount = d.PixelCount,
                    RgbConfiguration = d.RgbConfiguration,
                    Protocol = d.Protocol,
                    Universe = d.Universe,
                    Port = d.Port,
                    IsEnabled = d.IsEnabled,
                    Segments = d.Segments.Select(s => new SegmentDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        DeviceId = s.DeviceId,
                        PixelCount = s.PixelCount,
                        Offset = s.Offset,
                        SortOrder = s.SortOrder,
                        IsEnabled = s.IsEnabled
                    }).ToList()
                })
                .ToListAsync();

            return Results.Ok(devices);
        })
        .WithName("GetDevices")
        .WithSummary("Get all WLED devices");

        // Get device by ID
        group.MapGet("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var device = await db.Devices
                .Include(d => d.Segments.OrderBy(s => s.SortOrder))
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
                return Results.NotFound();

            return Results.Ok(new DeviceDto
            {
                Id = device.Id,
                Name = device.Name,
                IpAddress = device.IpAddress,
                PixelCount = device.PixelCount,
                RgbConfiguration = device.RgbConfiguration,
                Protocol = device.Protocol,
                Universe = device.Universe,
                Port = device.Port,
                IsEnabled = device.IsEnabled,
                Segments = device.Segments.Select(s => new SegmentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    DeviceId = s.DeviceId,
                    PixelCount = s.PixelCount,
                    Offset = s.Offset,
                    SortOrder = s.SortOrder,
                    IsEnabled = s.IsEnabled
                }).ToList()
            });
        })
        .WithName("GetDevice")
        .WithSummary("Get a device by ID");

        // Create device
        group.MapPost("/", async (
            [FromBody] CreateDeviceDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var device = new WledDevice
            {
                Name = dto.Name,
                IpAddress = dto.IpAddress,
                PixelCount = dto.PixelCount,
                RgbConfiguration = dto.RgbConfiguration,
                Protocol = dto.Protocol,
                Universe = dto.Universe,
                Port = dto.Port
            };

            db.Devices.Add(device);
            await db.SaveChangesAsync();

            return Results.Created($"/api/devices/{device.Id}", new DeviceDto
            {
                Id = device.Id,
                Name = device.Name,
                IpAddress = device.IpAddress,
                PixelCount = device.PixelCount,
                RgbConfiguration = device.RgbConfiguration,
                Protocol = device.Protocol,
                Universe = device.Universe,
                Port = device.Port,
                IsEnabled = device.IsEnabled
            });
        })
        .WithName("CreateDevice")
        .WithSummary("Create a new WLED device");

        // Update device
        group.MapPut("/{id}", async (
            int id,
            [FromBody] UpdateDeviceDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var device = await db.Devices.FindAsync(id);
            if (device == null)
                return Results.NotFound();

            if (dto.Name != null) device.Name = dto.Name;
            if (dto.IpAddress != null) device.IpAddress = dto.IpAddress;
            if (dto.PixelCount.HasValue) device.PixelCount = dto.PixelCount.Value;
            if (dto.RgbConfiguration.HasValue) device.RgbConfiguration = dto.RgbConfiguration.Value;
            if (dto.Protocol.HasValue) device.Protocol = dto.Protocol.Value;
            if (dto.Universe.HasValue) device.Universe = dto.Universe.Value;
            if (dto.Port.HasValue) device.Port = dto.Port.Value;
            if (dto.IsEnabled.HasValue) device.IsEnabled = dto.IsEnabled.Value;

            device.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok();
        })
        .WithName("UpdateDevice")
        .WithSummary("Update a WLED device");

        // Delete device
        group.MapDelete("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var device = await db.Devices.FindAsync(id);
            if (device == null)
                return Results.NotFound();

            db.Devices.Remove(device);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteDevice")
        .WithSummary("Delete a WLED device");

        return app;
    }
}
