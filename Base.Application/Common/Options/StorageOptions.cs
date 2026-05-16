namespace Base.Application.Common.Options;

public sealed class StorageOptions
{
    public string Provider { get; init; } = "Local";
    public string LocalPath { get; init; } = string.Empty;
    public List<string> AllowedExtensions { get; init; } = [];
    public int MaxFileSizeMB { get; init; }
}
