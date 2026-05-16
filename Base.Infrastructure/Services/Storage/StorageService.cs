using Base.Application.Common.Constants;
using Base.Application.Common.DTOs;
using Base.Application.Common.Enums;
using Base.Application.Contracts.Storage;
using Base.Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Services.Storage;

internal class StorageService(IConfiguration config, IHttpContextAccessor accessor) : IStorageService
{
    private readonly string _basePath = config["Storage:LocalPath"] ?? "storage";
    private readonly string _baseApiUrl = config["Settings:baseApiUrl"] ?? "baseApiUrl";
    private readonly IHttpContextAccessor _httpContextAccessor = accessor;

    // -------------------------
    // UPLOAD
    // -------------------------
    public async Task<StorageFileResult> UploadAsync(
        IFormFile file,
        FileUploadType fileUploadType,
        CancellationToken ct = default)
    {
        Guard.AgainstNull(file);

        string folder = StoragePaths.Get(fileUploadType);

        string key = GenerateKey(file.FileName);
        string fullPath = Path.Combine(_basePath, folder, key);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream, ct);
        }

        return new StorageFileResult
        {
            Key = key,
            FileName = file.FileName,
            ContentType = file.ContentType,
            Size = file.Length,
            PublicUrl = await GetPublicUrlAsync(key, folder)
        };
    }

    // -------------------------
    // DOWNLOAD (STREAMING)
    // -------------------------
    public async Task<Stream> OpenReadStreamAsync(
    FileUploadType type,
    string key,
    CancellationToken ct = default)
    {
        string folder = StoragePaths.Get(type);

        string fullPath = Path.Combine(_basePath, folder, key);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException("File not found", fullPath);

        return new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);
    }

    // -------------------------
    // DELETE
    // -------------------------
    public Task DeleteAsync(FileUploadType fileUploadType, string key, CancellationToken ct = default)
    {
        string folder = StoragePaths.Get(fileUploadType);
        var fullPath = Path.Combine(_basePath, folder, key);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    // -------------------------
    // PUBLIC URL
    // -------------------------
    public Task<string> GetPublicUrlAsync(string key, string folder)
    {
        var request = _httpContextAccessor.HttpContext?.Request;

        var baseUrl = request is null
            ? _baseApiUrl
            : $"{request.Scheme}://{request.Host}";

        return Task.FromResult($"{baseUrl}/storage/{folder.Replace("\\", "/")}/{key.Replace("\\", "/")}");
    }

    // -------------------------
    // KEY GENERATION
    // -------------------------
    private static string GenerateKey(string fileName)
    {
        var ext = Path.GetExtension(fileName);
        return $"{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid()}{ext}";
    }
}
