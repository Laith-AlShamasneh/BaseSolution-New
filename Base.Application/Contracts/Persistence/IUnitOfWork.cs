namespace Base.Application.Contracts.Persistence;

public interface IUnitOfWork : IAsyncDisposable
{
    Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken ct = default);
    Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken ct = default);
}
