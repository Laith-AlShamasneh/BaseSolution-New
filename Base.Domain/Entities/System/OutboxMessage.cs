using Base.Domain.Common;

namespace Base.Domain.Entities.System;

public class OutboxMessage
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ScheduledAtUtc { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
    public int RetryCount { get; set; }
    public string? LastError { get; set; }
    public OutboxStatus Status { get; set; }
    public bool IsProcessing { get; set; }
    public DateTime? ProcessingAtUtc { get; set; }
    public Guid? CorrelationId { get; set; }
    public string? IdempotencyKey { get; set; }
}