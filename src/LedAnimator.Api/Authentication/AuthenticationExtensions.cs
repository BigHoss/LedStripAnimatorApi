using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace LedAnimator.Api.Authentication;

public static class AuthenticationExtensions
{
    public const string ApiKeyScheme = "ApiKey";
    public const string CompositeScheme = "CompositeAuth";

    public static AuthenticationBuilder AddApiKeyAuthentication(
        this AuthenticationBuilder builder,
        Action<ApiKeyAuthenticationOptions>? configureOptions = null)
    {
        return builder.AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
            ApiKeyScheme,
            configureOptions ?? (_ => { }));
    }

    public static IServiceCollection AddLedAnimatorAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var authBuilder = services.AddAuthentication(options =>
        {
            options.DefaultScheme = CompositeScheme;
            options.DefaultChallengeScheme = CompositeScheme;
        });

        // Add API key authentication
        authBuilder.AddApiKeyAuthentication();

        // Add JWT Bearer for OIDC if configured
        var oidcAuthority = configuration["Authentication:OIDC:Authority"];
        if (!string.IsNullOrEmpty(oidcAuthority))
        {
            authBuilder.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = oidcAuthority;
                options.Audience = configuration["Authentication:OIDC:Audience"] ?? "ledanimator-api";
                options.RequireHttpsMetadata = configuration.GetValue("Authentication:OIDC:RequireHttps", true);
            });

            // Add policy scheme to try multiple authentication methods
            authBuilder.AddPolicyScheme(CompositeScheme, CompositeScheme, options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    // Check for API key first
                    if (context.Request.Headers.ContainsKey("X-Api-Key") ||
                        context.Request.Query.ContainsKey("api_key"))
                    {
                        return ApiKeyScheme;
                    }

                    // Check for Bearer token
                    var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
                    if (authHeader?.StartsWith("Bearer ") == true)
                    {
                        return JwtBearerDefaults.AuthenticationScheme;
                    }

                    // Default to Identity cookies
                    return Microsoft.AspNetCore.Identity.IdentityConstants.ApplicationScheme;
                };
            });
        }
        else
        {
            // Without OIDC, use simpler policy
            authBuilder.AddPolicyScheme(CompositeScheme, CompositeScheme, options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    if (context.Request.Headers.ContainsKey("X-Api-Key") ||
                        context.Request.Query.ContainsKey("api_key"))
                    {
                        return ApiKeyScheme;
                    }

                    return Microsoft.AspNetCore.Identity.IdentityConstants.ApplicationScheme;
                };
            });
        }

        return services;
    }
}
