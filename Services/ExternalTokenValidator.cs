using System.IdentityModel.Tokens.Jwt;
using Google.Apis.Auth;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace HealthSense.Services;

public record ExternalIdentity(string Provider, string Subject, string? Email, bool EmailVerified, string? Name);

public interface IExternalTokenValidator
{
    Task<ExternalIdentity?> ValidateAsync(string provider, string idToken);
}

public class ExternalTokenValidator(IConfiguration config) : IExternalTokenValidator
{
    private static readonly ConfigurationManager<OpenIdConnectConfiguration> AppleConfig = new(
        "https://appleid.apple.com/.well-known/openid-configuration",
        new OpenIdConnectConfigurationRetriever());

    public async Task<ExternalIdentity?> ValidateAsync(string provider, string idToken)
    {
        try
        {
            return provider.ToLowerInvariant() switch
            {
                "google" => await Google(idToken),
                "apple" => await Apple(idToken),
                _ => null
            };
        }
        catch { return null; }   // أي فشل في التحقق = توكن مرفوض
    }

    private async Task<ExternalIdentity> Google(string idToken)
    {
        var p = await GoogleJsonWebSignature.ValidateAsync(idToken,
            new GoogleJsonWebSignature.ValidationSettings { Audience = new[] { config["Google:ClientId"]! } });
        return new("Google", p.Subject, p.Email, p.EmailVerified, p.Name);
    }

    private async Task<ExternalIdentity?> Apple(string idToken)
    {
        var cfg = await AppleConfig.GetConfigurationAsync(CancellationToken.None);
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(idToken, new TokenValidationParameters
        {
            ValidIssuer = "https://appleid.apple.com",
            ValidAudience = config["Apple:ClientId"],
            IssuerSigningKeys = cfg.SigningKeys,
            ValidateLifetime = true
        });
        if (!result.IsValid) return null;

        string? Get(string k) => result.Claims.TryGetValue(k, out var v) ? v?.ToString() : null;
        return new("Apple", Get("sub")!, Get("email"),
            string.Equals(Get("email_verified"), "true", StringComparison.OrdinalIgnoreCase), null);
    }
}