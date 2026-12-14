namespace Application.Features.Products.Dtos;

public sealed record DeleteProductResponse(
    Guid Id,
    string Name,
    decimal Price);
