using Application.Abstractions.Persistence;
using Dapper;
using Domain.Entities;

namespace Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IDbSession _dbSession;

    public UserRepository(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT 
                ""Id"",
                ""Name"",
                ""Email"",
                ""PasswordHash"",
                ""Role""
            FROM ""Users""
            WHERE ""Email"" = @Email
            LIMIT 1;
        ";

        return await _dbSession.Connection
            .QueryFirstOrDefaultAsync<User>(
                new CommandDefinition(
                    sql,
                    new { Email = email },
                    cancellationToken: cancellationToken));
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO ""Users""
            (
                ""Id"",
                ""Name"",
                ""Email"",
                ""PasswordHash"",
                ""Role""
            )
            VALUES
            (
                @Id,
                @Name,
                @Email,
                @PasswordHash,
                @Role
            );
        ";

        await _dbSession.Connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                user,
                cancellationToken: cancellationToken
            )
        );
    }
}
