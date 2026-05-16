using Microsoft.AspNetCore.Http;

namespace Base.Application.Common.DTOs;

public class EmailMessage
{
    public string To { get; set; } = string.Empty;
    public List<string>? Cc { get; set; }
    public List<string>? Bcc { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public List<IFormFile>? Attachments { get; set; }
}