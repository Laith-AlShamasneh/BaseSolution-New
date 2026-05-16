namespace Base.Infrastructure.Logging;

public class AppLog
{
    public long Id { get; set; }
    public DateTime TimestampUtc { get; set; }
    public string Level { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Exception { get; set; }
    public string? Template { get; set; }
    public string? Application { get; set; }
    public string? Environment { get; set; }
    public string? RequestPath { get; set; }
    public string? HttpMethod { get; set; }
    public int? StatusCode { get; set; }
    public string? IpAddress { get; set; }
    public string? UserId { get; set; }
    public string? TraceId { get; set; }
    public string? UserAgent { get; set; }
    public string? CorrelationId { get; set; }
    public string? MachineName { get; set; }
    public string? ExceptionType { get; set; }
    public string? PropertiesJson { get; set; }
}
