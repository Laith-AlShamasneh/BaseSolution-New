using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Communication.Sms;

public interface ISmsService
{
    Task SendAsync(SmsMessage message, CancellationToken ct = default);
}
