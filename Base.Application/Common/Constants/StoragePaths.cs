using Base.Application.Common.Enums;

namespace Base.Application.Common.Constants;

public static class StoragePaths
{
    private static readonly IReadOnlyDictionary<FileUploadType, string> Paths
        = new Dictionary<FileUploadType, string>
        {
            { FileUploadType.UserProfileImage, "assets/images/users/profile" },
            { FileUploadType.UserCoverImage, "assets/images/users/cover" },
            { FileUploadType.Document, "assets/images/users/documents" },
        };

    public static string Get(FileUploadType type)
    {
        if (!Paths.TryGetValue(type, out var path))
        {
            throw new InvalidOperationException(
                $"No storage path configured for upload type '{type}'.");
        }

        return path;
    }
}
