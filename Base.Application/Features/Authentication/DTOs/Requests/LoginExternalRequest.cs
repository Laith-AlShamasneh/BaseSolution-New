namespace Base.Application.Features.Authentication.DTOs.Requests;

public sealed record LoginExternalRequest
{
    public int ProviderTypeId { get; init; }
    public string IdentityToken { get; init; } = null!;
}
