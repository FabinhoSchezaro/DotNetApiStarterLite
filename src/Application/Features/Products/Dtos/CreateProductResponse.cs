namespace Application.Features.Products.Dtos;

public sealed record CreateProductResponse(
    Guid Id,
    string Name,
    decimal Price);
