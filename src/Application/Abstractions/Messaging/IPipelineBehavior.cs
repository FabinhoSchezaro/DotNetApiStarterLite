namespace Application.Abstractions.Messaging;

/// <summary>Próxima etapa do pipeline: o behavior seguinte ou, no fim, o handler.</summary>
public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

/// <summary>
/// Etapa transversal do pipeline de um pedido (logging, validação, retry,
/// transação...). Os behaviors rodam na ordem em que foram registrados no DI:
/// o primeiro registrado é o mais externo. Um behavior decide pelo tipo do
/// pedido se deve agir (ex.: retry só em queries, transação só em commands)
/// e chama <paramref name="next"/> para seguir o pipeline; não chamar
/// <paramref name="next"/> interrompe o pedido.
/// </summary>
public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : notnull
{
    Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}
