using Application.Abstractions.Persistence;
using Application.Features.Products.Commands;
using Application.Features.Products.Dtos;
using Application.Abstractions.Messaging;

namespace Application.Features.Products.Handlers;

public sealed class DeleteProductHandler : IRequestHandler<DeleteProductCommand, DeleteProductResponse>
{
    private readonly IProductRepository _repository;

    public DeleteProductHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<DeleteProductResponse> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            throw new KeyNotFoundException("Product not found");

        await _repository.DeleteAsync(product, cancellationToken);

        return new DeleteProductResponse(product.Id, product.Name, product.Price);
    }
}
