using Application.Abstractions.Messaging;
using Application.Features.Products.Queries;
using Application.Features.Products.Dtos;
using Application.Abstractions.Persistence;
using Shared.Pagination;
using Shared.Results;

namespace Application.Features.Products.Handlers;

public sealed class GetProductsHandler
    : IRequestHandler<GetProductsQuery, Result<PagedResult<GetProductResponse>>>
{
    private readonly IProductRepository _repository;

    public GetProductsHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<PagedResult<GetProductResponse>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var pagedRequest = new PagedRequest
        {
            Page = request.Page,
            PageSize = request.PageSize
        };

        var items = await _repository.GetPagedAsync(pagedRequest, cancellationToken);

        var total = await _repository.CountAsync(cancellationToken);

        var result = items
            .Select(p => new GetProductResponse(p.Id, p.Name, p.Price))
            .ToList();

        return Result<PagedResult<GetProductResponse>>.Success(
            new PagedResult<GetProductResponse>(
                result,
                total,
                pagedRequest.Page,
                pagedRequest.PageSize));
    }
}
