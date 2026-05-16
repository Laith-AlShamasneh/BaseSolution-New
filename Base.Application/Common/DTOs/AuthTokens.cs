using System.Security.Claims;

namespace Base.Application.Common.DTOs;

public sealed class JwtUser
{
    public long UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string? UserName { get; init; }
    public string? PhoneNumber { get; init; }
    public IReadOnlyList<int> Roles { get; init; } = [];
    public IReadOnlyList<string> Permissions { get; init; } = [];

    // Multi-tenant / enterprise readiness
    public string? TenantId { get; init; }

    // External login support (VERY important)
    public bool IsExternalLogin { get; init; }
    public string? ExternalProvider { get; init; }
    public string? ExternalProviderKey { get; init; }

    // Token safety / session tracking
    public string? SessionId { get; init; }
    public DateTime? TokenIssuedAtUtc { get; init; }
}

public class JwtTokenResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public class TokenValidationResult
{
    public bool IsValid { get; set; }
    public ClaimsPrincipal? Principal { get; set; }
    public string? Error { get; set; }
}