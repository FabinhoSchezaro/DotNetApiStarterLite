using Application.Abstractions.Persistence;
using Application.Features.Products.Commands;
using Application.Features.Products.Dtos;
using FluentValidation;
using Application.Abstractions.Messaging;
using Shared.Results;

namespace Application.Features.Products.Handlers;

public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand, UpdateProductResponse>
{
    private readonly IProductRepository _repository;
    private readonly IValidator<UpdateProductCommand> _validator;

    public UpdateProductHandler(IProductRepository repository, IValidator<UpdateProductCommand> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<UpdateProductResponse> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            throw new KeyNotFoundException(Errors.Products.NotFound.Message);

        product.Update(request.Name, request.Price);

        await _repository.UpdateAsync(product, cancellationToken);

        return new UpdateProductResponse(product.Id, product.Name, product.Price);
    }
}
