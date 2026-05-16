using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Communication.Eamil;

public interface IEmailService
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
}
