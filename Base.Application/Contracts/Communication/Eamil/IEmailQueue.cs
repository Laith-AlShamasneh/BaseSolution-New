using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Communication.Eamil;

public interface IEmailQueue
{
    ValueTask EnqueueAsync(EmailMessage message, CancellationToken ct = default);
    ValueTask<EmailMessage> DequeueAsync(CancellationToken ct);
}
