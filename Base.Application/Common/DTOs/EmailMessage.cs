using Base.Application.Common.Enums;

namespace Base.Application.Common.DTOs;

public class EmailMessage
{
    public string To { get; set; } = string.Empty;
    public List<string>? Cc { get; set; }
    public List<string>? Bcc { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
    public List<EmailAttachment>? Attachments { get; set; }
}

public class EmailAttachment
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public FileUploadType UploadType { get; set; }
    public string Key { get; set; } = string.Empty;
    public Stream Stream { get; set; } = Stream.Null;
}
