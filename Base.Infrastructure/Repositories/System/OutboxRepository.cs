using Base.Application.Features.System.Interfaces;
using Base.Domain.Entities.System;
using Base.Infrastructure.Persistence.Execution;

namespace Base.Infrastructure.Repositories.System;

internal sealed class OutboxRepository(IDapperExecutor db) : IOutboxRepository
{
    private readonly IDapperExecutor _db = db;

    public async Task AddAsync(OutboxMessage message, CancellationToken ct)
    {
        await _db.ExecuteAsync(
            "usp_Outbox_Add",
            new
            {
                message.Id,
                message.Type,
                message.Payload,
                message.CreatedAtUtc,
                message.ScheduledAtUtc,
                message.Status,
                message.RetryCount,
                message.CorrelationId,
                message.IdempotencyKey
            },
            ct: ct);
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(
    int batchSize,
    CancellationToken ct)
    {
        var result = await _db.QueryListAsync<OutboxMessage>(
            "usp_Outbox_GetPending",
            new
            {
                BatchSize = batchSize
            },
            ct: ct);

        return result;
    }

    public async Task MarkProcessingAsync(Guid id, CancellationToken ct)
    {
        await _db.ExecuteAsync(
            "usp_Outbox_MarkProcessing",
            new
            {
                Id = id,
                ProcessingAtUtc = DateTime.UtcNow
            },
            ct: ct);
    }

    public async Task MarkProcessedAsync(Guid id, CancellationToken ct)
    {
        await _db.ExecuteAsync(
            "usp_Outbox_MarkProcessed",
            new
            {
                Id = id,
                ProcessedAtUtc = DateTime.UtcNow
            },
            ct: ct);
    }

    public async Task MarkFailedAsync(
    Guid id,
    string error,
    int retryCount,
    CancellationToken ct)
    {
        await _db.ExecuteAsync(
            "usp_Outbox_MarkFailed",
            new
            {
                Id = id,
                Error = error,
                RetryCount = retryCount,
                ProcessingAtUtc = DateTime.UtcNow,
                IsProcessing = 0
            },
            ct: ct);
    }
}
