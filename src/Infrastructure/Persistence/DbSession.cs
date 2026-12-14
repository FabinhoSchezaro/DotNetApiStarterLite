using Application.Abstractions.Persistence;
using System.Data;

namespace Infrastructure.Persistence;

public sealed class DbSession : IDbSession
{
    public IDbConnection Connection { get; }

    public DbSession(IDbConnection connection)
    {
        Connection = connection;
    }

    public void Dispose()
    {
        if (Connection.State != ConnectionState.Closed)
            Connection.Close();

        Connection.Dispose();
    }
}
