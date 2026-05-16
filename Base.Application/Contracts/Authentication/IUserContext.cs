namespace Base.Application.Contracts.Authentication;

public interface IUserContext
{
    long? UserId { get; }
    bool IsAuthenticated { get; }
    string? UserName { get; }
    string? Email { get; }
    string? IpAddress { get; }
    string? UserAgent { get; }
    string? Language { get; }
    string? TenantId { get; }
    string? SessionId { get; }
    string? TraceId { get; }
}
