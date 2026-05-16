using System.Security.Claims;

namespace Base.Application.Common.DTOs;

public class JwtUser
{
    public long UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public IReadOnlyList<int> Roles { get; set; } = [];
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