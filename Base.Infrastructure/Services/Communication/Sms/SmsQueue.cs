using Base.Application.Common.DTOs;
using Base.Application.Contracts.Communication.Sms;
using Base.Domain.Common;
using System.Threading.Channels;

namespace Base.Infrastructure.Services.Communication.Sms;

internal class SmsQueue : ISmsQueue
{
    private readonly Channel<SmsMessage> _channel;

    public SmsQueue()
    {
        _channel = Channel.CreateUnbounded<SmsMessage>(
            new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = false
            });
    }

    public ValueTask EnqueueAsync(SmsMessage message, CancellationToken ct = default)
    {
        Guard.AgainstNull(message, nameof(message));

        return _channel.Writer.WriteAsync(message, ct);
    }

    public ValueTask<SmsMessage> DequeueAsync(CancellationToken ct)
    {
        return _channel.Reader.ReadAsync(ct);
    }
}