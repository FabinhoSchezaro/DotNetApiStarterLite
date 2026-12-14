using Application.Abstractions.Messaging;
using Application.Features.Products.Dtos;
using Shared.Pagination;
using Shared.Results;

namespace Application.Features.Products.Queries;

public sealed record GetProductsQuery(int Page = 1, int PageSize = 10) : IQuery<Result<PagedResult<GetProductResponse>>>;
