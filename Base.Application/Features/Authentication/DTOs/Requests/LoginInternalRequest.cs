namespace Base.Application.Features.Authentication.DTOs.Requests;

public sealed record LoginInternalRequest
{
    public string Email { get; init; } = null!;
    public string Password { get; init; } = null!;
}
