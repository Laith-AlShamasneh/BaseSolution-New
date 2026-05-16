using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Communication;

public interface ISmsService
{
    Task SendAsync(SmsMessage message, CancellationToken ct = default);
}
