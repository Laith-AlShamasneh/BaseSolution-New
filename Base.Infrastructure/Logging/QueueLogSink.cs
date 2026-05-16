using Serilog.Core;
using Serilog.Events;

namespace Base.Infrastructure.Logging;

public class QueueLogSink(ILogQueue queue) : ILogEventSink
{
    public void Emit(LogEvent logEvent)
    {
        queue.Enqueue(logEvent);
    }
}
