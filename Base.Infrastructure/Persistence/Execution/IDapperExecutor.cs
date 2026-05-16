using Dapper;
using System.Data;

namespace Base.Infrastructure.Persistence.Execution;

internal interface IDapperExecutor
{
    Task<int> ExecuteAsync(
        string sql,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default);

    Task<T> ExecuteMultipleAsync<T>(
        string sql,
        Func<SqlMapper.GridReader, Task<T>> map,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default);

    Task<T?> QuerySingleAsync<T>(
        string sql,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default);

    Task<IReadOnlyList<T>> QueryListAsync<T>(
        string sql,
        object? param = null,
        CommandType type = CommandType.StoredProcedure,
        CancellationToken ct = default);
}
