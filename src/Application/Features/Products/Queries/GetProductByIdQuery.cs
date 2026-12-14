using Application.Abstractions.Messaging;
using Application.Features.Products.Dtos;
using Shared.Results;

namespace Application.Features.Products.Queries;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<Result<GetProductResponse>>;
