namespace Base.Application.Contracts.System;

public interface IBackgroundJobService
{
    string Enqueue(Func<CancellationToken, Task> job);
    string Schedule(Func<CancellationToken, Task> job, TimeSpan delay);
    string Schedule(Func<CancellationToken, Task> job, DateTime executeAtUtc);
    bool Cancel(string jobId);
}
