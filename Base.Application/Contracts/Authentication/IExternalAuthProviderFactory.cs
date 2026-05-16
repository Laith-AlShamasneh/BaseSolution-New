namespace Base.Application.Contracts.Authentication;

public interface IExternalAuthProviderFactory
{
    IExternalAuthProvider Get(int providerTypeId);
}
