using Base.Application.Common.DTOs;
using Base.Application.Common.Options;
using Base.Application.Contracts.Communication.Eamil;
using Base.Domain.Common;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Base.Infrastructure.Services.Communication.Eamil;

internal class EmailService(IOptions<EmailOptions> options) : IEmailService
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        Guard.AgainstNull(message);

        const int retryCount = 3;

        for (int attempt = 1; attempt <= retryCount; attempt++)
        {
            try
            {
                using var client = new MailKit.Net.Smtp.SmtpClient();

                await client.ConnectAsync(
                    _options.Host,
                    _options.Port,
                    MailKit.Security.SecureSocketOptions.StartTls,
                    ct);

                await client.AuthenticateAsync(
                    _options.UserName,
                    _options.Password,
                    ct);

                var mime = BuildMimeMessage(message);

                await client.SendAsync(mime, ct);

                await client.DisconnectAsync(true, ct);

                return;
            }
            catch (Exception) when (attempt < retryCount)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), ct);
            }
        }

        throw new InvalidOperationException("Email sending failed after retries.");
    }

    // -------------------------
    // MIME BUILDER
    // -------------------------
    private MimeMessage BuildMimeMessage(EmailMessage message)
    {
        var mime = new MimeMessage();

        mime.From.Add(new MailboxAddress(_options.SenderName, _options.From));

        mime.To.AddRange(
            message.To.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => new MailboxAddress("", x.Trim()))
        );

        if (message.Cc?.Any() == true)
        {
            mime.Cc.AddRange(message.Cc.Select(x => new MailboxAddress("", x)));
        }

        if (message.Bcc?.Any() == true)
        {
            mime.Bcc.AddRange(message.Bcc.Select(x => new MailboxAddress("", x)));
        }

        mime.Subject = message.Subject;

        var builder = new BodyBuilder
        {
            HtmlBody = message.IsHtml ? message.Body : null,
            TextBody = message.IsHtml ? null : message.Body
        };

        // -------------------------
        // STREAM ATTACHMENTS
        // -------------------------
        if (message.Attachments?.Any() == true)
        {
            foreach (var att in message.Attachments)
            {
                builder.Attachments.Add(att.FileName, att.Stream, ContentType.Parse(att.ContentType));
            }
        }

        mime.Body = builder.ToMessageBody();

        return mime;
    }
}