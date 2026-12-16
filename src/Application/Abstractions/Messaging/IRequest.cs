namespace Application.Abstractions.Messaging;

/// <summary>Pedido (command ou query) que espera uma resposta do tipo <typeparamref name="TResponse"/>.</summary>
public interface IRequest<out TResponse>
{
}

/// <summary>Pedido sem resposta de negócio; o handler retorna <see cref="Unit"/>.</summary>
public interface IRequest : IRequest<Unit>
{
}
