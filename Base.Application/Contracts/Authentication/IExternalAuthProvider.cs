using Base.Application.Features.Authentication.DTOs;

namespace Base.Application.Contracts.Authentication;

public interface IExternalAuthProvider
{
    Task<ExternalProviderUser> ValidateTokenAsync(string identityToken, CancellationToken ct);
}
