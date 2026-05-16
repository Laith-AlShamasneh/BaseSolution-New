namespace Base.Application.Common.DTOs;

public class ValidationError
{
    public string Field { get; set; } = string.Empty;
    public string[] Errors { get; set; } = [];
}
