using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Communication.Sms;

public interface ISmsQueue
{
    ValueTask EnqueueAsync(SmsMessage message, CancellationToken ct = default);
    ValueTask<SmsMessage> DequeueAsync(CancellationToken ct);
}
