namespace Base.Application.Features.Authentication.DTOs;

public sealed record ExternalProviderUser
{
    public string ProviderKey { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? ProfileImageUrl { get; init; }
    public bool IsEmailVerified { get; init; }
}
