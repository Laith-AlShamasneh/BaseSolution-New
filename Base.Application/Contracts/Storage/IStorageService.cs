using Base.Application.Common.DTOs;
using Base.Application.Common.Enums;
using Microsoft.AspNetCore.Http;

namespace Base.Application.Contracts.Storage;

public interface IStorageService
{
    Task<StorageFileResult> UploadAsync(IFormFile file, FileUploadType fileUploadType, CancellationToken ct = default);
    Task<Stream> OpenReadStreamAsync(FileUploadType type, string key, CancellationToken ct = default);
    Task DeleteAsync(FileUploadType type, string key, CancellationToken ct = default);
    Task<string> GetPublicUrlAsync(string key, string folder);
}
