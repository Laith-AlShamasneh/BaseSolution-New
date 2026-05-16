using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Base.Infrastructure.Persistence.Connection;

internal sealed class SqlConnectionFactory(IConfiguration configuration) : ISqlConnectionFactory
{
    private readonly string _connectionString =
            configuration.GetConnectionString("SqlConnection")
            ?? throw new InvalidOperationException("Missing connection string.");

    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);
}
