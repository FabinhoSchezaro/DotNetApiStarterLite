namespace Application.Features.Products.Dtos;

public sealed record UpdateProductResponse(
    Guid Id,
    string Name,
    decimal Price);
