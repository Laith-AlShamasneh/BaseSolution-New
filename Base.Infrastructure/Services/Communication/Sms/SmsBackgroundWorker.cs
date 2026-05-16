using Base.Application.Contracts.Communication.Sms;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Base.Infrastructure.Services.Communication.Sms;

internal class SmsBackgroundWorker(
    ISmsQueue queue,
    ISmsService smsService,
    ILogger<SmsBackgroundWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("SMS Background Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var message = await queue.DequeueAsync(stoppingToken);

                await smsService.SendAsync(message, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process SMS from queue");
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}