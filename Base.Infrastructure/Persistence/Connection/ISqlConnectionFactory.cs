using System.Data;

namespace Base.Infrastructure.Persistence.Connection;

internal interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
