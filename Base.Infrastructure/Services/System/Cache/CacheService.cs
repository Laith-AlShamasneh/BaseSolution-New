using Base.Application.Contracts.System;

namespace Base.Infrastructure.Services.System.Cache;

internal class CacheService : ICacheService
{
    public Task<bool> ExistsAsync(string key, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiry = null, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
