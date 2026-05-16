using Base.Application.Common.DTOs;
using Base.Application.Features.Authentication.DTOs.Requests;
using Base.Application.Features.Authentication.DTOs.Responses;

namespace Base.Application.Features.Authentication.Interfaces;

public interface IAuthService
{
    Task<ServiceResponse<AuthResponse>> RegisterInternalAsync(
        RegisterInternalRequest request,
        CancellationToken cancellationToken = default);
    Task<ServiceResponse<AuthResponse>> RegisterExternalAsync(
        RegisterExternalRequest request,
        CancellationToken cancellationToken = default);
    Task<ServiceResponse<AuthResponse>> LoginInternalAsync(
        LoginInternalRequest request,
        CancellationToken cancellationToken = default);
    Task<ServiceResponse<AuthResponse>> LoginExternalAsync(
        LoginExternalRequest request,
        CancellationToken cancellationToken = default);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken,
        CancellationToken cancellationToken = default);
}
