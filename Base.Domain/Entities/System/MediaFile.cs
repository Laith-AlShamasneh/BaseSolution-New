using Base.Domain.Common;

namespace Base.Domain.Entities.System;

public class MediaFile : AuditableEntity
{
    public long MediaFileId { get; set; }
    public int MediaCategoryId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string? PublicUrl { get; set; }
}
