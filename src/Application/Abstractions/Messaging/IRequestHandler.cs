namespace Application.Abstractions.Messaging;

/// <summary>
/// Handler de um <see cref="IRequest{TResponse}"/>. Deve existir exatamente um
/// handler registrado para cada tipo de pedido; o dispatcher falha com erro
/// claro se não houver nenhum ou se houver mais de um.
/// </summary>
public interface IRequestHandler<in TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
