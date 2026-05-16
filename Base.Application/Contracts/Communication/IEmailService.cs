using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Communication;

public interface IEmailService
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
}
