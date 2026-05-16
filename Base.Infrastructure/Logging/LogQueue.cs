using Serilog.Events;
using System.Threading.Channels;

namespace Base.Infrastructure.Logging;

public class LogQueue : ILogQueue
{
    private readonly Channel<LogEvent> _channel =
        Channel.CreateUnbounded<LogEvent>();

    public void Enqueue(LogEvent logEvent)
    {
        _channel.Writer.TryWrite(logEvent);
    }

    public bool TryDequeue(out LogEvent logEvent)
    {
        return _channel.Reader.TryRead(out logEvent!);
    }
}
