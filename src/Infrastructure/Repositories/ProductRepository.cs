using Application.Abstractions.Persistence;
using Dapper;
using Domain.Entities;
using Shared.Pagination;

namespace Infrastructure.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly IDbSession _dbSession;

    public ProductRepository(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT "Id", "Name", "Price"
            FROM "Products"
            WHERE "Id" = @Id;
            """;

        return await _dbSession.Connection.QueryFirstOrDefaultAsync<Product>(
            new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<Product>> GetPagedAsync(PagedRequest pagedRequest, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT "Id", "Name", "Price"
            FROM "Products"
            ORDER BY "Name"
            LIMIT @PageSize OFFSET @Offset;
            """;

        return (await _dbSession.Connection.QueryAsync<Product>(
            new CommandDefinition(
                sql,
                new { pagedRequest.PageSize, pagedRequest.Offset },
                cancellationToken: cancellationToken))).ToList();
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken)
    {
        const string sql = """SELECT COUNT(*) FROM "Products";""";

        return await _dbSession.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO "Products" ("Id", "Name", "Price")
            VALUES (@Id, @Name, @Price);
            """;

        await _dbSession.Connection.ExecuteAsync(
            new CommandDefinition(sql, product, cancellationToken: cancellationToken));
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE "Products"
            SET "Name" = @Name, "Price" = @Price
            WHERE "Id" = @Id;
            """;

        await _dbSession.Connection.ExecuteAsync(
            new CommandDefinition(sql, product, cancellationToken: cancellationToken));
    }

    public async Task DeleteAsync(Product product, CancellationToken cancellationToken)
    {
        const string sql = """DELETE FROM "Products" WHERE "Id" = @Id;""";

        await _dbSession.Connection.ExecuteAsync(
            new CommandDefinition(sql, new { product.Id }, cancellationToken: cancellationToken));
    }
}
