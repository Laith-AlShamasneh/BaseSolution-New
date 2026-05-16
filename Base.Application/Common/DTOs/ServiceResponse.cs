using Base.Application.Common.Enums;

namespace Base.Application.Common.DTOs;

public class ServiceResponse<T>
{
    public OperationStatus Status { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? ErrorCode { get; init; }
    public List<ValidationError>? ValidationErrors { get; init; }
    public T? Data { get; init; }
    public string? TraceId { get; init; }
    public bool IsSuccess => Status is OperationStatus.Success
                          or OperationStatus.Created
                          or OperationStatus.Updated
                          or OperationStatus.Deleted;

    public static ServiceResponse<T> SuccessResponse(
        T data,
        string message,
        OperationStatus status = OperationStatus.Success)
    {
        return new()
        {
            Status = status,
            Data = data,
            Message = message
        };
    }

    public static ServiceResponse<T> FailureResponse(
        OperationStatus status,
        string message,
        string? errorCode = null,
        List<ValidationError>? validationErrors = null)
    {
        return new()
        {
            Status = status,
            Message = message,
            ErrorCode = errorCode,
            ValidationErrors = validationErrors
        };
    }
}