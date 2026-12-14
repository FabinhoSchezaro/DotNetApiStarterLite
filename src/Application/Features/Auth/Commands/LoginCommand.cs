using Application.Abstractions.Messaging;
using Application.Features.Auth.Dtos;
using Shared.Results;

namespace Application.Features.Auth.Commands;

public sealed record LoginCommand(string Email, string Password) : ICommand<Result<LoginResponse>>;
