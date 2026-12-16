using Application.Abstractions.Persistence;
using Application.Features.Products.Commands;
using Application.Features.Products.Dtos;
using Domain.Entities;
using FluentValidation;
using Application.Abstractions.Messaging;

namespace Application.Features.Products.Handlers;

public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, CreateProductResponse>
{
    private readonly IProductRepository _repository;
    private readonly IValidator<CreateProductCommand> _validator;

    public CreateProductHandler(IProductRepository repository, IValidator<CreateProductCommand> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<CreateProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = new Product(request.Name, request.Price);

        await _repository.AddAsync(product, cancellationToken);

        return new CreateProductResponse(product.Id, product.Name, product.Price);
    }
}
