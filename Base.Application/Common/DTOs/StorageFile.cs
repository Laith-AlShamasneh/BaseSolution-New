namespace Base.Application.Common.DTOs;

public sealed class StorageFileResult
{
    public string Key { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Size { get; set; }
    public string? PublicUrl { get; set; }
}