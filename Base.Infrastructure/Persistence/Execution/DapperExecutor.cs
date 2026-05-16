using Base.Infrastructure.Persistence.Connection;
using Base.Infrastructure.Persistence.UnitOfWork;
using Dapper;
using System.Data;

namespace Base.Infrastructure.Persistence.Execution;

internal sealed class DapperExecutor(
    ISqlConnectionFactory factory,
    IUnitOfWorkAccessor uow) : IDapperExecutor
{
    private readonly ISqlConnectionFactory _factory = factory;
    private readonly IUnitOfWorkAccessor _uow = uow;

    private IDbConnection Connection => _factory.CreateConnection();
    private IDbTransaction? Transaction => _uow.CurrentTransaction;

    public async Task<int> ExecuteAsync(
        string sql,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default)
    {
        return await Connection.ExecuteAsync(sql, param, Transaction, commandType: type);
    }

    public async Task<T> ExecuteMultipleAsync<T>(
    string sql,
    Func<SqlMapper.GridReader, Task<T>> map,
    object? param = null,
    CommandType type = CommandType.StoredProcedure,
    CancellationToken ct = default)
    {
        using var multi = await Connection.QueryMultipleAsync(
            sql,
            param,
            Transaction,
            commandType: type);

        return await map(multi);
    }

    public async Task<T?> QuerySingleAsync<T>(
        string sql,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default)
    {
        return await Connection.QueryFirstOrDefaultAsync<T>(sql, param, Transaction, commandType: type);
    }

    public async Task<IReadOnlyList<T>> QueryListAsync<T>(
        string sql,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default)
    {
        var result = await Connection.QueryAsync<T>(sql, param, Transaction, commandType: type);
        return result.AsList();
    }
}