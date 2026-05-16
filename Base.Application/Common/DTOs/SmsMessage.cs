namespace Base.Application.Common.DTOs;

public class SmsMessage
{
    public string To { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? SenderId { get; set; }
}
