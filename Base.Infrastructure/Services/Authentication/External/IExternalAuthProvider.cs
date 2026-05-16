using Base.Application.Features.Authentication.DTOs;

namespace Base.Infrastructure.Services.Authentication.External;

internal interface IExternalAuthProvider
{
    int ProviderTypeId { get; }

    Task<ExternalProviderUser> ValidateAsync(
        string identityToken,
        CancellationToken ct = default);
}
