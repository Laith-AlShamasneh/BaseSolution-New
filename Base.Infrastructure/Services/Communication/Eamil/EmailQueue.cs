using Base.Application.Common.DTOs;
using Base.Application.Contracts.Communication.Eamil;
using System.Threading.Channels;

namespace Base.Infrastructure.Services.Communication.Eamil;

internal class EmailQueue : IEmailQueue
{
    private readonly Channel<EmailMessage> _channel;

    public EmailQueue()
    {
        _channel = Channel.CreateBounded<EmailMessage>(
            new BoundedChannelOptions(1000)
            {
                SingleReader = true,
                FullMode = BoundedChannelFullMode.Wait
            });
    }

    public ValueTask EnqueueAsync(EmailMessage message, CancellationToken ct = default)
        => _channel.Writer.WriteAsync(message, ct);

    public ValueTask<EmailMessage> DequeueAsync(CancellationToken ct)
        => _channel.Reader.ReadAsync(ct);
}