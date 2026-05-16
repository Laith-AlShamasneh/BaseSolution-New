using System.Data;

namespace Base.Infrastructure.Persistence.UnitOfWork;

internal interface IUnitOfWorkAccessor
{
    IDbTransaction? CurrentTransaction { get; }
}
