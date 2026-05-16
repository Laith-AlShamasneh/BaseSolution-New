using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog.Events;

namespace Base.Infrastructure.Logging;

public class LogWorker(IServiceProvider provider, ILogQueue queue) : BackgroundService
{
    private readonly IServiceProvider _provider = provider;
    private readonly ILogQueue _queue = queue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            while (_queue.TryDequeue(out var log))
            {
                try
                {
                    using var scope = _provider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<LoggingDbContext>();

                    db.Logs.Add(new AppLog
                    {
                        TimestampUtc = log.Timestamp.UtcDateTime,
                        Level = log.Level.ToString(),
                        Message = log.RenderMessage(),
                        Exception = log.Exception?.ToString(),
                        Template = log.MessageTemplate.Text,
                        MachineName = Environment.MachineName,
                        Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                        TraceId = log.Properties.TryGetValue("TraceId", out var t)
                            ? t.ToString()
                            : null
                    });

                    await db.SaveChangesAsync(stoppingToken);
                }
                catch
                {
                }
            }

            await Task.Delay(200, stoppingToken);
        }
    }
}
