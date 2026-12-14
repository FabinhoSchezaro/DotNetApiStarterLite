using Application.Abstractions.Messaging;
using Application.Features.Products.Dtos;

namespace Application.Features.Products.Commands;

public sealed record UpdateProductCommand(Guid Id, string Name, decimal Price) : ICommand<UpdateProductResponse>;
