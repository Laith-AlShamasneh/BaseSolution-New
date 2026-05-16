using Base.Application.Common.DTOs;
using Base.Application.Contracts.Communication.Sms;

namespace Base.Infrastructure.Services.Communication.Sms;

internal class SmsService : ISmsService
{
    public Task SendAsync(SmsMessage message, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
