namespace Base.Application.Features.Authentication.DTOs.Responses;

public sealed record AuthResponse
{
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string? PhoneNumber { get; init; }
    public IReadOnlyDictionary<int, string> Roles { get; init; } = new Dictionary<int, string>();
    public bool IsEmailVerified { get; init; }
    public bool IsPhoneNumberVerified { get; init; }
    public string? ProfileImageUrl { get; init; }
    public TokenResponse Tokens { get; init; } = null!;
}
