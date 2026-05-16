using Base.Application.Common.DTOs;
using Base.Application.Features.Authentication.DTOs;

namespace Base.Application.Features.Authentication.Interfaces;

public interface IExternalAuthService
{
    Task<ServiceResponse<ExternalProviderUser>> ValidateTokenAsync(
        int providerId,
        string identityToken,
        CancellationToken cancellationToken = default);
}
