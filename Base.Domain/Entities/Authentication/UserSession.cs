namespace Base.Domain.Entities.Authentication;

public class UserSession
{
    public long UserSessionId { get; set; }
    public long UserId { get; set; }
    public int DeviceTypeId { get; set; }
    public string? DeviceToken { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime LastActivityAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
