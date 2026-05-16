using Base.Application.Contracts.System;

namespace Base.Infrastructure.Services.System.BackgroundJobs;

internal class BackgroundJobService : IBackgroundJobService
{
    public bool Cancel(string jobId)
    {
        throw new NotImplementedException();
    }

    public string Enqueue(Func<CancellationToken, Task> job)
    {
        throw new NotImplementedException();
    }

    public string Schedule(Func<CancellationToken, Task> job, TimeSpan delay)
    {
        throw new NotImplementedException();
    }

    public string Schedule(Func<CancellationToken, Task> job, DateTime executeAtUtc)
    {
        throw new NotImplementedException();
    }
}
