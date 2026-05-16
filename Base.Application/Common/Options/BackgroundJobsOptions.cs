namespace Base.Application.Common.Options;

public sealed class BackgroundJobsOptions
{
    public int RetryCount { get; init; }
    public int RetryDelaySeconds { get; init; }
}
