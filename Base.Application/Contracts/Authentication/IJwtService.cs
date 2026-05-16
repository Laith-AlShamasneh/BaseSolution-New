using Base.Application.Common.DTOs;
using System.Security.Claims;

namespace Base.Application.Contracts.Authentication;

public interface IJwtService
{
    string GenerateAccessToken(JwtUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    bool IsTokenValid(string token);
}
