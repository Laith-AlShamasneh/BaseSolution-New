using Base.Domain.Common;

namespace Base.Domain.Entities.Authentication;

public class User : AuditableEntity
{
    public long UserId { get; set; }
    public long PersonId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int? PreferredLanguageId { get; set; }
    public bool IsEmailConfirmed { get; set; } = false;
    public bool IsPhoneConfirmed { get; set; } = false;
    public bool IsLocked { get; set; } = false;
}
