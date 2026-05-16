using Base.Application.Contracts.Authentication;
using Base.Application.Features.Authentication.DTOs;

namespace Base.Infrastructure.Services.Authentication.External.AppleProvider;

internal class AppleAuthProvider : IExternalAuthProvider
{
    public Task<ExternalProviderUser> ValidateTokenAsync(string identityToken, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
