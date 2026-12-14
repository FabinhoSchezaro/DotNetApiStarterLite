using Application.Abstractions.Messaging;
using Application.Features.Products.Dtos;

namespace Application.Features.Products.Commands;

public sealed record CreateProductCommand(string Name, decimal Price) : ICommand<CreateProductResponse>;

