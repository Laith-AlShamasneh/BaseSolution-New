using Microsoft.AspNetCore.Http;

namespace Base.Application.Features.Authentication.DTOs.Requests;

public sealed record RegisterInternalRequest
{
    public string FirstName { get; init; } = null!;
    public string LastName { get; init; } = null!;
    public int GenderId { get; init; }
    public DateTime? BirthDate { get; init; }
    public string Email { get; init; } = null!;
    public string Password { get; init; } = null!;
    public string? PhoneNumber { get; init; }
    public int? NationalityId { get; init; }
    public int? PreferredLanguageId { get; init; }
    public int RoleId { get; init; }
    public IFormFile? ProfileImage { get; init; }
}
