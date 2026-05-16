using Base.Application.Contracts.Persistence;
using Base.Infrastructure.Persistence.Connection;
using System.Data;

namespace Base.Infrastructure.Persistence.UnitOfWork;

internal sealed class UnitOfWork(ISqlConnectionFactory factory) : IUnitOfWork, IUnitOfWorkAccessor
{
    private readonly ISqlConnectionFactory _factory = factory;

    private IDbConnection? _connection;
    private IDbTransaction? _transaction;

    public IDbTransaction? CurrentTransaction => _transaction;

    private IDbConnection Connection
    {
        get
        {
            _connection ??= _factory.CreateConnection();

            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            return _connection;
        }
    }

    public async Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
    {
        EnsureConnection();
        _transaction = Connection.BeginTransaction();

        try
        {
            await action(ct);
            _transaction.Commit();
        }
        catch
        {
            _transaction.Rollback();
            throw;
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken ct = default)
    {
        EnsureConnection();
        _transaction = Connection.BeginTransaction();

        try
        {
            var result = await action(ct);
            _transaction.Commit();
            return result;
        }
        catch
        {
            _transaction.Rollback();
            throw;
        }
        finally
        {
            DisposeTransaction();
        }
    }

    private void EnsureConnection()
    {
        if (_connection is null)
            _connection = _factory.CreateConnection();

        if (_connection.State != ConnectionState.Open)
            _connection.Open();
    }

    private void DisposeTransaction()
    {
        _transaction?.Dispose();
        _transaction = null;
    }

    public async ValueTask DisposeAsync()
    {
        DisposeTransaction();

        if (_connection is IAsyncDisposable a)
            await a.DisposeAsync();
        else
            _connection?.Dispose();

        _connection = null;
    }
}
