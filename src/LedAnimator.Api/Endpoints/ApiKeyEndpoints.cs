using System.Security.Claims;
using LedAnimator.Api.Authentication;
using LedAnimator.Api.Data;
using LedAnimator.Shared.DTOs;
using LedAnimator.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LedAnimator.Api.Endpoints;

public static class ApiKeyEndpoints
{
    public static IEndpointRouteBuilder MapApiKeyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/apikeys")
            .WithTags("API Keys")
            .WithOpenApi()
            .RequireAuthorization();

        // Get all API keys for current user
        group.MapGet("/", async (
            ClaimsPrincipal user,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var query = db.ApiKeys.AsQueryable();
            if (!isAdmin)
            {
                query = query.Where(k => k.UserId == userId);
            }

            var keys = await query
                .OrderByDescending(k => k.CreatedAt)
                .Select(k => new ApiKeyDto
                {
                    Id = k.Id,
                    Name = k.Name,
                    KeyPrefix = k.KeyPrefix,
                    IsEnabled = k.IsEnabled,
                    ExpiresAt = k.ExpiresAt,
                    Scopes = k.Scopes,
                    LastUsedAt = k.LastUsedAt,
                    CreatedAt = k.CreatedAt
                })
                .ToListAsync();

            return Results.Ok(keys);
        })
        .WithName("GetApiKeys")
        .WithSummary("Get all API keys for the current user");

        // Create a new API key
        group.MapPost("/", async (
            [FromBody] CreateApiKeyDto dto,
            ClaimsPrincipal user,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Results.Unauthorized();

            // Generate the key
            var rawKey = ApiKeyAuthenticationHandler.GenerateApiKey();
            var keyHash = ApiKeyAuthenticationHandler.HashApiKey(rawKey);
            var keyPrefix = rawKey[..8];

            var apiKey = new ApiKey
            {
                Name = dto.Name,
                KeyHash = keyHash,
                KeyPrefix = keyPrefix,
                UserId = userId,
                ExpiresAt = dto.ExpiresAt,
                Scopes = dto.Scopes
            };

            db.ApiKeys.Add(apiKey);
            await db.SaveChangesAsync();

            // Return the full key ONLY at creation time
            return Results.Created($"/api/apikeys/{apiKey.Id}", new ApiKeyCreatedDto
            {
                Id = apiKey.Id,
                Name = apiKey.Name,
                Key = rawKey,
                KeyPrefix = keyPrefix,
                ExpiresAt = apiKey.ExpiresAt
            });
        })
        .WithName("CreateApiKey")
        .WithSummary("Create a new API key");

        // Delete API key
        group.MapDelete("/{id}", async (
            int id,
            ClaimsPrincipal user,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var apiKey = await db.ApiKeys.FindAsync(id);
            if (apiKey == null)
                return Results.NotFound();

            if (!isAdmin && apiKey.UserId != userId)
                return Results.Forbid();

            db.ApiKeys.Remove(apiKey);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteApiKey")
        .WithSummary("Delete an API key");

        // Enable/Disable API key
        group.MapPatch("/{id}/toggle", async (
            int id,
            ClaimsPrincipal user,
            [FromServices] LedAnimatorDbContext db) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = user.IsInRole("Admin");

            var apiKey = await db.ApiKeys.FindAsync(id);
            if (apiKey == null)
                return Results.NotFound();

            if (!isAdmin && apiKey.UserId != userId)
                return Results.Forbid();

            apiKey.IsEnabled = !apiKey.IsEnabled;
            await db.SaveChangesAsync();

            return Results.Ok(new { apiKey.IsEnabled });
        })
        .WithName("ToggleApiKey")
        .WithSummary("Enable or disable an API key");

        return app;
    }
}
