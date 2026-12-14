namespace Application.Features.Products.Dtos;

public sealed record GetProductResponse(
    Guid Id,
    string Name,
    decimal Price);
