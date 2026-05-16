using Base.Application.Contracts.Authentication;
using Base.Application.Features.Authentication.DTOs;

namespace Base.Infrastructure.Services.Authentication.External.GoogleProvider;

internal class GoogleAuthProvider : IExternalAuthProvider
{
    public Task<ExternalProviderUser> ValidateTokenAsync(string identityToken, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
