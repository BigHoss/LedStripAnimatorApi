using LedAnimator.Api.Data;
using LedAnimator.Shared.DTOs;
using LedAnimator.Shared.Enums;
using LedAnimator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Endpoints;

public static class EffectEndpoints
{
    public static IEndpointRouteBuilder MapEffectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/effects")
            .WithTags("Effects")
            .WithOpenApi()
            .RequireAuthorization();

        // Get all effects
        group.MapGet("/", async ([FromServices] LedAnimatorDbContext db) =>
        {
            var effects = await db.Effects
                .OrderBy(e => e.Name)
                .Select(e => new EffectDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    EffectType = e.EffectType,
                    Target = e.Target,
                    PrimaryColor = e.PrimaryColor,
                    SecondaryColor = e.SecondaryColor,
                    TertiaryColor = e.TertiaryColor,
                    Brightness = e.Brightness,
                    Speed = e.Speed,
                    Intensity = e.Intensity,
                    Mirror = e.Mirror,
                    Reverse = e.Reverse,
                    CustomParameters = e.CustomParameters,
                    Description = e.Description
                })
                .ToListAsync();

            return Results.Ok(effects);
        })
        .WithName("GetEffects")
        .WithSummary("Get all effects");

        // Get available effect types
        group.MapGet("/types", () =>
        {
            var types = Enum.GetValues<EffectType>()
                .Select(t => new { Value = (int)t, Name = t.ToString() });

            return Results.Ok(types);
        })
        .WithName("GetEffectTypes")
        .WithSummary("Get all available effect types");

        // Get effect by ID
        group.MapGet("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var effect = await db.Effects.FindAsync(id);
            if (effect == null)
                return Results.NotFound();

            return Results.Ok(new EffectDto
            {
                Id = effect.Id,
                Name = effect.Name,
                EffectType = effect.EffectType,
                Target = effect.Target,
                PrimaryColor = effect.PrimaryColor,
                SecondaryColor = effect.SecondaryColor,
                TertiaryColor = effect.TertiaryColor,
                Brightness = effect.Brightness,
                Speed = effect.Speed,
                Intensity = effect.Intensity,
                Mirror = effect.Mirror,
                Reverse = effect.Reverse,
                CustomParameters = effect.CustomParameters,
                Description = effect.Description
            });
        })
        .WithName("GetEffect")
        .WithSummary("Get an effect by ID");

        // Create effect
        group.MapPost("/", async (
            [FromBody] CreateEffectDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var effect = new Effect
            {
                Name = dto.Name,
                EffectType = dto.EffectType,
                Target = dto.Target,
                PrimaryColor = dto.PrimaryColor,
                SecondaryColor = dto.SecondaryColor,
                TertiaryColor = dto.TertiaryColor,
                Brightness = dto.Brightness,
                Speed = dto.Speed,
                Intensity = dto.Intensity,
                Mirror = dto.Mirror,
                Reverse = dto.Reverse,
                CustomParameters = dto.CustomParameters,
                Description = dto.Description
            };

            db.Effects.Add(effect);
            await db.SaveChangesAsync();

            return Results.Created($"/api/effects/{effect.Id}", new EffectDto
            {
                Id = effect.Id,
                Name = effect.Name,
                EffectType = effect.EffectType,
                Target = effect.Target,
                PrimaryColor = effect.PrimaryColor,
                SecondaryColor = effect.SecondaryColor,
                TertiaryColor = effect.TertiaryColor,
                Brightness = effect.Brightness,
                Speed = effect.Speed,
                Intensity = effect.Intensity,
                Mirror = effect.Mirror,
                Reverse = effect.Reverse,
                CustomParameters = effect.CustomParameters,
                Description = effect.Description
            });
        })
        .WithName("CreateEffect")
        .WithSummary("Create a new effect");

        // Update effect
        group.MapPut("/{id}", async (
            int id,
            [FromBody] UpdateEffectDto dto,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var effect = await db.Effects.FindAsync(id);
            if (effect == null)
                return Results.NotFound();

            if (dto.Name != null) effect.Name = dto.Name;
            if (dto.EffectType.HasValue) effect.EffectType = dto.EffectType.Value;
            if (dto.Target.HasValue) effect.Target = dto.Target.Value;
            if (dto.PrimaryColor != null) effect.PrimaryColor = dto.PrimaryColor;
            if (dto.SecondaryColor != null) effect.SecondaryColor = dto.SecondaryColor;
            if (dto.TertiaryColor != null) effect.TertiaryColor = dto.TertiaryColor;
            if (dto.Brightness.HasValue) effect.Brightness = dto.Brightness.Value;
            if (dto.Speed.HasValue) effect.Speed = dto.Speed.Value;
            if (dto.Intensity.HasValue) effect.Intensity = dto.Intensity.Value;
            if (dto.Mirror.HasValue) effect.Mirror = dto.Mirror.Value;
            if (dto.Reverse.HasValue) effect.Reverse = dto.Reverse.Value;
            if (dto.CustomParameters != null) effect.CustomParameters = dto.CustomParameters;
            if (dto.Description != null) effect.Description = dto.Description;

            effect.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            return Results.Ok();
        })
        .WithName("UpdateEffect")
        .WithSummary("Update an effect");

        // Delete effect
        group.MapDelete("/{id}", async (int id, [FromServices] LedAnimatorDbContext db) =>
        {
            var effect = await db.Effects.FindAsync(id);
            if (effect == null)
                return Results.NotFound();

            db.Effects.Remove(effect);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteEffect")
        .WithSummary("Delete an effect");

        return app;
    }
}
