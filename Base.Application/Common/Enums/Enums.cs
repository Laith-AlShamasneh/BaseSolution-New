namespace Base.Application.Common.Enums;

public enum HttpResponseStatus
{
    OK = 200,
    Created = 201,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404,
    Conflict = 409,
    InternalServerError = 500
}

public enum OperationStatus
{
    Success,
    Created,
    Updated,
    Deleted,
    NotFound,
    Unauthorized,
    Forbidden,
    ValidationError,
    Conflict,
    Error
}

public enum OtpPurpose
{
    Login,
    Register,
    PasswordReset,
    TwoFactorAuth
}

public enum FileUploadType : byte
{
    Unknown = 0,
    UserProfileImage = 1,
    UserCoverImage = 2,
    Document = 10
}
