using Base.Application.Common.DTOs;

namespace Base.API.Responses;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public string? ErrorCode { get; init; }

    public T? Data { get; init; }

    public List<ValidationError>? ValidationErrors { get; init; }

    public string? TraceId { get; init; }
}
