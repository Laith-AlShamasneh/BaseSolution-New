using Serilog.Events;

namespace Base.Infrastructure.Logging;

public interface ILogQueue
{
    void Enqueue(LogEvent logEvent);
    bool TryDequeue(out LogEvent logEvent);
}
