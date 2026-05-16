using Base.Application.Common.DTOs;
using Base.Application.Contracts.Communication.Eamil;
using Base.Application.Contracts.Storage;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Base.Infrastructure.Services.Communication.Eamil;

internal class EmailBackgroundWorker(
    IEmailQueue queue,
    IEmailService emailService,
    IStorageService storageService,
    ILogger<EmailBackgroundWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Email Background Worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            EmailMessage? message = null;

            try
            {
                message = await queue.DequeueAsync(stoppingToken);

                await AttachStreamsAsync(message, stoppingToken);

                await emailService.SendAsync(message, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process email from queue");
            }
            finally
            {
                DisposeStreams(message);
            }
        }
    }

    // -------------------------
    // ATTACH STREAMS FROM STORAGE
    // -------------------------
    private async Task AttachStreamsAsync(
        EmailMessage message,
        CancellationToken ct)
    {
        if (message.Attachments is null || message.Attachments.Count == 0)
            return;

        foreach (var att in message.Attachments)
        {
            var stream = await storageService.OpenReadStreamAsync(
                att.UploadType,
                att.Key,
                ct);

            att.Stream = stream;
        }
    }

    // -------------------------
    // CLEANUP STREAMS
    // -------------------------
    private static void DisposeStreams(EmailMessage? message)
    {
        if (message?.Attachments is null)
            return;

        foreach (var att in message.Attachments)
        {
            att.Stream?.Dispose();
        }
    }
}