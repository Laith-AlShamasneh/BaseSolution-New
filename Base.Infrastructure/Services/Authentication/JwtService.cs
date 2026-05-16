using Base.Application.Common.DTOs;
using Base.Application.Contracts.Authentication;
using System.Security.Claims;
using Base.Application.Common.Options;
using global::System.IdentityModel.Tokens.Jwt;
using global::System.Security.Cryptography;
using global::System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;

namespace Base.Infrastructure.Services.Authentication;

internal class JwtService(IOptions<JwtOptions> jwtOption) : IJwtService
{
    private readonly JwtOptions _options = jwtOption.Value;

    // -------------------------
    // ACCESS TOKEN
    // -------------------------
    public string GenerateAccessToken(JwtUser user)
    {
        var claims = BuildClaims(user);

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SecretKey));

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_options.AccessTokenExpirationMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    // -------------------------
    // REFRESH TOKEN
    // -------------------------
    public string GenerateRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        return Convert.ToBase64String(bytes);
    }

    // -------------------------
    // VALIDATE TOKEN (signature + issuer + audience)
    // -------------------------
    public bool IsTokenValid(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        try
        {
            var parameters = GetValidationParameters();

            handler.ValidateToken(token, parameters, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // -------------------------
    // EXTRACT PRINCIPAL FROM EXPIRED TOKEN
    // -------------------------
    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();

        try
        {
            var parameters = GetValidationParameters();
            parameters.ValidateLifetime = false;

            var principal = handler.ValidateToken(token, parameters, out var securityToken);

            if (securityToken is not JwtSecurityToken jwt ||
                !jwt.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            {
                return null;
            }

            return principal;
        }
        catch
        {
            return null;
        }
    }

    // -------------------------
    // PRIVATE HELPERS
    // -------------------------
    private static IEnumerable<Claim> BuildClaims(JwtUser user)
    {
        var claims = new List<Claim>
        {
            // Core identity
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Email, user.Email)
        };

        // Optional identity fields
        if (!string.IsNullOrWhiteSpace(user.UserName))
            claims.Add(new Claim(ClaimTypes.Name, user.UserName));

        if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            claims.Add(new Claim(ClaimTypes.MobilePhone, user.PhoneNumber));

        // Roles (standardize as strings)
        if (user.Roles is { Count: > 0 })
        {
            claims.AddRange(
                user.Roles
                    .Distinct()
                    .Select(r => new Claim(ClaimTypes.Role, r.ToString()))
            );
        }

        // Permissions (custom claim)
        if (user.Permissions is { Count: > 0 })
        {
            claims.AddRange(
                user.Permissions
                    .Distinct()
                    .Select(p => new Claim("permission", p))
            );
        }

        // Tenant support
        if (!string.IsNullOrWhiteSpace(user.TenantId))
        {
            claims.Add(new Claim("tenant_id", user.TenantId));
        }

        // External auth tracking
        if (user.IsExternalLogin)
        {
            claims.Add(new Claim("is_external", "true"));

            if (!string.IsNullOrWhiteSpace(user.ExternalProvider))
                claims.Add(new Claim("external_provider", user.ExternalProvider));

            if (!string.IsNullOrWhiteSpace(user.ExternalProviderKey))
                claims.Add(new Claim("external_key", user.ExternalProviderKey));
        }

        // Session tracking (VERY important for refresh/logout)
        if (!string.IsNullOrWhiteSpace(user.SessionId))
        {
            claims.Add(new Claim("session_id", user.SessionId));
        }

        // Token issued time (security + revocation)
        if (user.TokenIssuedAtUtc.HasValue)
        {
            claims.Add(new Claim(
                "iat_utc",
                user.TokenIssuedAtUtc.Value.ToUniversalTime().ToString("O")));
        }

        return claims;
    }

    private TokenValidationParameters GetValidationParameters()
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            ValidIssuer = _options.Issuer,
            ValidAudience = _options.Audience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_options.SecretKey))
        };
    }
}
