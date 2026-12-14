using Application.Abstractions.Messaging;
using Application.Features.Products.Dtos;

namespace Application.Features.Products.Commands;

public sealed record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResponse>;
