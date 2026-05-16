namespace Base.API.Context;

using Base.Application.Contracts.Authentication;
using Base.Domain.Common;
using System.Security.Claims;

public sealed class HttpUserContext(IHttpContextAccessor accessor)
    : IUserContext
{
    private HttpContext? HttpContext => accessor.HttpContext;

    private ClaimsPrincipal? User => HttpContext?.User;

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated == true;

    public long? UserId =>
        TryGetLongClaim(ClaimTypes.NameIdentifier);

    public string? UserName =>
        GetClaim(ClaimTypes.Name);

    public string? Email =>
        GetClaim(ClaimTypes.Email);

    public string? TenantId =>
        GetClaim("tenant_id");

    public string? SessionId =>
        GetClaim("session_id");

    public string? TraceId =>
        HttpContext?.TraceIdentifier;

    public Language Language =>
    HttpContext?.Items["Language"] is Language language
        ? language
        : Language.En;

    public string IpAddress =>
        HttpContext?.Connection.RemoteIpAddress?.ToString()
        ?? string.Empty;

    public string UserAgent =>
        HttpContext?.Request.Headers.UserAgent.ToString()
        ?? string.Empty;

    private string? GetClaim(string claimType)
    {
        return User?.FindFirst(claimType)?.Value;
    }

    private long? TryGetLongClaim(string claimType)
    {
        var value = GetClaim(claimType);

        return long.TryParse(value, out var id)
            ? id
            : null;
    }
}
