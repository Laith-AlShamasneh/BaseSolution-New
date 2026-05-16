namespace Base.Application.Features.Authentication.DTOs.Responses;

public sealed record TokenResponse
{
    public string AccessToken { get; init; } = null!;
    public string RefreshToken { get; init; } = null!;
}
