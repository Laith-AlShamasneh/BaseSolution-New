using Base.Application.Common.Enums;

namespace Base.Application.Common.DTOs;

public class OtpRequest
{
    public string Key { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public int Length { get; set; } = 6;
    public TimeSpan Expiry { get; set; } = TimeSpan.FromMinutes(5);
}

public class OtpSendRequest
{
    public string Key { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
}
public class OtpValidationResult
{
    public bool IsValid { get; set; }
    public string? Error { get; set; }
    public int RemainingAttempts { get; set; }
}