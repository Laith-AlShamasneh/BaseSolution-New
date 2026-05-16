namespace Base.Application.Common.DTOs;

public class StorageFileResult
{
    public string Key { get; set; } = string.Empty;
    public string? PublicUrl { get; set; }
    public long SizeBytes { get; set; }
    public string FileName { get; set; } = string.Empty;
}