namespace Base.Application.Common.Options;

public sealed class CacheOptions
{
    public int DefaultSlidingMinutes { get; init; }
    public int DefaultAbsoluteMinutes { get; init; }
}
