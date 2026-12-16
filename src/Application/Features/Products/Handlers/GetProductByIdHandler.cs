using Application.Abstractions.Messaging;
using Application.Features.Products.Dtos;
using Application.Abstractions.Persistence;
using Application.Features.Products.Queries;
using Shared.Results;

namespace Application.Features.Products.Handlers;

public sealed class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Result<GetProductResponse>>
{
    private readonly IProductRepository _repository;

    public GetProductByIdHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<GetProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            return Result<GetProductResponse>.Failure(Errors.Products.NotFound);

        return Result<GetProductResponse>.Success(new GetProductResponse(product.Id, product.Name, product.Price));
    }
}
