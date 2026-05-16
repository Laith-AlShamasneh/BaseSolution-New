using Base.Application.Common.DTOs;

namespace Base.API.Responses;

public sealed class ResponseMapper
{
    public ApiResponse<T> Map<T>(ServiceResponse<T> response)
    {
        return new ApiResponse<T>
        {
            Success = response.IsSuccess,
            Message = response.Message,
            ErrorCode = response.ErrorCode,
            ValidationErrors = response.ValidationErrors,
            TraceId = response.TraceId,
            Data = response.Data
        };
    }
}
