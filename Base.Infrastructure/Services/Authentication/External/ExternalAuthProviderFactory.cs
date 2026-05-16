using Base.Application.Contracts.Authentication;
using Base.Infrastructure.Services.Authentication.External.AppleProvider;
using Base.Infrastructure.Services.Authentication.External.GoogleProvider;
using Microsoft.Extensions.DependencyInjection;

namespace Base.Infrastructure.Services.Authentication.External;

public class ExternalAuthProviderFactory : IExternalAuthProviderFactory
{
    private readonly IServiceProvider _provider;

    public ExternalAuthProviderFactory(IServiceProvider provider)
    {
        _provider = provider;
    }

    public IExternalAuthProvider Get(int providerTypeId)
    {
        return providerTypeId switch
        {
            1 => _provider.GetRequiredService<GoogleAuthProvider>(),
            2 => _provider.GetRequiredService<AppleAuthProvider>(),
            _ => throw new NotSupportedException("Unsupported provider")
        };
    }
}
