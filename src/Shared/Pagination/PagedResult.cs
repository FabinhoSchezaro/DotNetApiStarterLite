namespace Shared.Pagination;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalItems, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}
