using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using LedAnimator.Api.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LedAnimator.Api.Authentication;

public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private const string ApiKeyHeaderName = "X-Api-Key";
    private const string ApiKeyQueryParam = "api_key";

    private readonly LedAnimatorDbContext _dbContext;

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        LedAnimatorDbContext dbContext)
        : base(options, logger, encoder)
    {
        _dbContext = dbContext;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Try to get API key from header or query string
        string? apiKey = null;

        if (Request.Headers.TryGetValue(ApiKeyHeaderName, out var headerValue))
        {
            apiKey = headerValue.FirstOrDefault();
        }
        else if (Request.Query.TryGetValue(ApiKeyQueryParam, out var queryValue))
        {
            apiKey = queryValue.FirstOrDefault();
        }

        if (string.IsNullOrEmpty(apiKey))
        {
            return AuthenticateResult.NoResult();
        }

        // Validate API key
        var keyPrefix = apiKey.Length >= 8 ? apiKey[..8] : apiKey;
        var keyHash = HashApiKey(apiKey);

        var storedKey = await _dbContext.ApiKeys
            .FirstOrDefaultAsync(k =>
                k.KeyPrefix == keyPrefix &&
                k.KeyHash == keyHash &&
                k.IsEnabled &&
                (k.ExpiresAt == null || k.ExpiresAt > DateTime.UtcNow));

        if (storedKey == null)
        {
            return AuthenticateResult.Fail("Invalid API key");
        }

        // Update last used
        storedKey.LastUsedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        // Create claims
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, storedKey.UserId),
            new(ClaimTypes.Name, storedKey.Name),
            new("api_key_id", storedKey.Id.ToString())
        };

        // Add scope claims
        foreach (var scope in storedKey.Scopes.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            claims.Add(new Claim("scope", scope.Trim()));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }

    public static string HashApiKey(string apiKey)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(apiKey));
        return Convert.ToBase64String(bytes);
    }

    public static string GenerateApiKey()
    {
        var bytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").TrimEnd('=');
    }
}

public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
}
