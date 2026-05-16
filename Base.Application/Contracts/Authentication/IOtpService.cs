using Base.Application.Common.DTOs;

namespace Base.Application.Contracts.Authentication;

public interface IOtpService
{
    Task<string> GenerateAsync(OtpRequest request, CancellationToken ct = default);
    Task SendAsync(OtpSendRequest request, CancellationToken ct = default);
    Task<OtpValidationResult> ValidateAsync(OtpRequest request, CancellationToken ct = default);
    Task InvalidateAsync(string key, CancellationToken ct = default);
}
