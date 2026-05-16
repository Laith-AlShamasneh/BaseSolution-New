namespace Base.Application.Features.Authentication.DTOs.Requests;

public sealed record RegisterExternalRequest
{
    public int ProviderTypeId { get; init; }
    public string IdentityToken { get; init; } = null!;
    public int RoleId { get; init; }
    public int? GenderId { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? PhoneNumber { get; init; }
    public string? NationalityId { get; init; }
    public int? PreferredLanguageId { get; init; }
}
