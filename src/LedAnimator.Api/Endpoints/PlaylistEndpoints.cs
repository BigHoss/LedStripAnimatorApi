using LedAnimator.Api.Data;
using LedAnimator.Shared.DTOs;
using LedAnimator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Endpoints;

public static class PlaylistEndpoints
{
    public static IEndpointRouteBuilder MapPlaylistEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/playlists")
            .WithTags("Playlists")
            .WithOpenApi()
            .RequireAuthorization();

        // Get all playlists
        group.MapGet("/", async ([FromServices] LedAnimatorDbContext db) =>
        {
            var playlists = await db.Playlists
                .Include(p => p.Items)
                    .ThenInclude(i => i.Effect)
                .OrderBy(p => p.Name)
                .Select(p => new PlaylistDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Loop = p.Loop,
                    EndStateEffectId = p.EndStateEffectId,
                    Description = p.Description,
                    Items = p.Items.OrderBy(i => i.SortOrder).Select(i => new PlaylistItemDto
                    {
                        Id = i.Id,
                        EffectId = i.EffectId,
                        EffectName = i.Effect != null ? i.Effect.Name : null,
                        DurationMs = i.DurationMs,
                        SortOrder = i.SortOrder,
                        TransitionMs = i.TransitionMs
                    }).ToList()
                })
                .ToListAsync();

            return Results.Ok(playlists);
        })
        .WithName("GetPlaylists")
        .WithSummary("Get all playlists");

        // Get playlist by ID
        group.MapGet("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var playlist = await db.Playlists
                .Include(p => p.Items)
                    .ThenInclude(i => i.Effect)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (playlist == null)
                return Results.NotFound();

            return Results.Ok(new PlaylistDto
            {
                Id = playlist.Id,
                Name = playlist.Name,
                Loop = playlist.Loop,
                EndStateEffectId = playlist.EndStateEffectId,
                Description = playlist.Description,
                Items = playlist.Items.OrderBy(i => i.SortOrder).Select(i => new PlaylistItemDto
                {
                    Id = i.Id,
                    EffectId = i.EffectId,
                    EffectName = i.Effect?.Name,
                    DurationMs = i.DurationMs,
                    SortOrder = i.SortOrder,
                    TransitionMs = i.TransitionMs
                }).ToList()
            });
        })
        .WithName("GetPlaylist")
        .WithSummary("Get a playlist by ID");

        // Create playlist
        group.MapPost("/", async (
            [FromBody] CreatePlaylistDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var playlist = new Playlist
            {
                Name = dto.Name,
                Loop = dto.Loop,
                EndStateEffectId = dto.EndStateEffectId,
                Description = dto.Description
            };

            // Add items
            foreach (var itemDto in dto.Items)
            {
                playlist.Items.Add(new PlaylistItem
                {
                    EffectId = itemDto.EffectId,
                    DurationMs = itemDto.DurationMs,
                    SortOrder = itemDto.SortOrder,
                    TransitionMs = itemDto.TransitionMs
                });
            }

            db.Playlists.Add(playlist);
            await db.SaveChangesAsync();

            return Results.Created($"/api/playlists/{playlist.Id}", new PlaylistDto
            {
                Id = playlist.Id,
                Name = playlist.Name,
                Loop = playlist.Loop,
                EndStateEffectId = playlist.EndStateEffectId,
                Description = playlist.Description,
                Items = playlist.Items.Select(i => new PlaylistItemDto
                {
                    Id = i.Id,
                    EffectId = i.EffectId,
                    DurationMs = i.DurationMs,
                    SortOrder = i.SortOrder,
                    TransitionMs = i.TransitionMs
                }).ToList()
            });
        })
        .WithName("CreatePlaylist")
        .WithSummary("Create a new playlist");

        // Update playlist
        group.MapPut("/{id}", async (
            int id,
            [FromBody] UpdatePlaylistDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var playlist = await db.Playlists.FindAsync(id);
            if (playlist == null)
                return Results.NotFound();

            if (dto.Name != null) playlist.Name = dto.Name;
            if (dto.Loop.HasValue) playlist.Loop = dto.Loop.Value;
            if (dto.EndStateEffectId.HasValue) playlist.EndStateEffectId = dto.EndStateEffectId.Value;
            if (dto.Description != null) playlist.Description = dto.Description;

            playlist.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok();
        })
        .WithName("UpdatePlaylist")
        .WithSummary("Update a playlist");

        // Add item to playlist
        group.MapPost("/{id}/items", async (
            int id,
            [FromBody] CreatePlaylistItemDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var playlist = await db.Playlists.FindAsync(id);
            if (playlist == null)
                return Results.NotFound();

            var item = new PlaylistItem
            {
                PlaylistId = id,
                EffectId = dto.EffectId,
                DurationMs = dto.DurationMs,
                SortOrder = dto.SortOrder,
                TransitionMs = dto.TransitionMs
            };

            db.PlaylistItems.Add(item);
            await db.SaveChangesAsync();

            return Results.Created($"/api/playlists/{id}/items/{item.Id}", new PlaylistItemDto
            {
                Id = item.Id,
                EffectId = item.EffectId,
                DurationMs = item.DurationMs,
                SortOrder = item.SortOrder,
                TransitionMs = item.TransitionMs
            });
        })
        .WithName("AddPlaylistItem")
        .WithSummary("Add an item to a playlist");

        // Remove item from playlist
        group.MapDelete("/{playlistId}/items/{itemId}", async (
            int playlistId,
            int itemId,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var item = await db.PlaylistItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.PlaylistId == playlistId);

            if (item == null)
                return Results.NotFound();

            db.PlaylistItems.Remove(item);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("RemovePlaylistItem")
        .WithSummary("Remove an item from a playlist");

        // Delete playlist
        group.MapDelete("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var playlist = await db.Playlists.FindAsync(id);
            if (playlist == null)
                return Results.NotFound();

            db.Playlists.Remove(playlist);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeletePlaylist")
        .WithSummary("Delete a playlist");

        return app;
    }
}
