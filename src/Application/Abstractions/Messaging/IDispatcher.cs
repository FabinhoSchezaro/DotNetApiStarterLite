namespace Application.Abstractions.Messaging;

/// <summary>Envia commands e queries para o handler registrado, passando pelo pipeline de behaviors.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);

    Task Send(IRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// Publica notificações e eventos de domínio para todos os handlers
/// registrados do tipo concreto publicado, em sequência. Sem handlers, é
/// um no-op; se um handler lançar exceção, ela propaga e os handlers
/// seguintes não rodam.
/// </summary>
public interface IPublisher
{
    Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
        where TNotification : notnull;
}

/// <summary>Dispatcher próprio do template: <see cref="ISender"/> + <see cref="IPublisher"/>.</summary>
public interface IDispatcher : ISender, IPublisher
{
}
