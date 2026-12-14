using System.Data;

namespace Application.Abstractions.Persistence;

public interface IDbSession : IDisposable
{
    IDbConnection Connection { get; }
}
