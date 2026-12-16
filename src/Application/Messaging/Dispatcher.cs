using System.Reflection;
using Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Messaging;

/// <summary>
/// Dispatcher próprio do template (sem biblioteca externa de mediator).
///
/// Como funciona:
/// - <see cref="Send{TResponse}"/> resolve, no escopo da requisição, o único
///   <see cref="IRequestHandler{TRequest,TResponse}"/> do tipo concreto do
///   pedido e o envolve nos <see cref="IPipelineBehavior{TRequest,TResponse}"/>
///   registrados, na ordem de registro (o primeiro é o mais externo).
/// - <see cref="Publish{TNotification}"/> resolve todos os
///   <see cref="INotificationHandler{TNotification}"/> do tipo concreto
///   publicado e os executa em sequência; exceção propaga e interrompe os
///   seguintes (o Outbox depende disso para agendar o retry).
///
/// O dispatcher é registrado como Scoped e recebe o
/// <see cref="IServiceProvider"/> do escopo atual, então handlers, behaviors
/// e suas dependências (repositórios, sessão de banco) vivem no escopo da
/// requisição, nunca como singleton.
/// </summary>
public sealed class Dispatcher : IDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public Dispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // O tipo concreto decide o handler (o pedido pode chegar como
        // ICommand<T>/IQuery<T>); a reflexão fica só nesta entrada e o
        // restante do caminho é fortemente tipado.
        var method = typeof(Dispatcher)
            .GetMethod(nameof(SendCore), BindingFlags.Instance | BindingFlags.NonPublic)!
            .MakeGenericMethod(request.GetType(), typeof(TResponse));

        return (Task<TResponse>)method.Invoke(this, [request, cancellationToken])!;
    }

    public async Task Send(IRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await Send<Unit>(request, cancellationToken);
    }

    public Task Publish<TNotification>(
        TNotification notification,
        CancellationToken cancellationToken = default)
        where TNotification : notnull
    {
        ArgumentNullException.ThrowIfNull(notification);

        var method = typeof(Dispatcher)
            .GetMethod(nameof(PublishCore), BindingFlags.Instance | BindingFlags.NonPublic)!
            .MakeGenericMethod(notification.GetType());

        return (Task)method.Invoke(this, [notification, cancellationToken])!;
    }

    private async Task<TResponse> SendCore<TRequest, TResponse>(
        TRequest request,
        CancellationToken cancellationToken)
        where TRequest : IRequest<TResponse>
    {
        cancellationToken.ThrowIfCancellationRequested();

        var handlers = _serviceProvider
            .GetServices<IRequestHandler<TRequest, TResponse>>()
            .ToList();

        if (handlers.Count == 0)
        {
            throw new InvalidOperationException(
                $"Nenhum handler registrado para o pedido '{typeof(TRequest).FullName}'. " +
                $"Crie uma classe implementando IRequestHandler<{typeof(TRequest).Name}, {typeof(TResponse).Name}> " +
                "no assembly da Application (o registro é por varredura) ou registre o handler manualmente no DI.");
        }

        if (handlers.Count > 1)
        {
            var names = string.Join(", ", handlers.Select(h => h.GetType().FullName));
            throw new InvalidOperationException(
                $"Mais de um handler registrado para o pedido '{typeof(TRequest).FullName}': {names}. " +
                "Deve existir exatamente um handler por pedido.");
        }

        var handler = handlers[0];
        RequestHandlerDelegate<TResponse> next =
            () => handler.Handle(request, cancellationToken);

        // GetServices devolve na ordem de registro; compor de trás para
        // frente faz o primeiro registrado ser o behavior mais externo.
        var behaviors = _serviceProvider
            .GetServices<IPipelineBehavior<TRequest, TResponse>>()
            .ToList();

        for (var i = behaviors.Count - 1; i >= 0; i--)
        {
            var behavior = behaviors[i];
            var inner = next;
            next = () => behavior.Handle(request, inner, cancellationToken);
        }

        return await next();
    }

    private async Task PublishCore<TNotification>(
        TNotification notification,
        CancellationToken cancellationToken)
        where TNotification : notnull
    {
        var handlers = _serviceProvider
            .GetServices<INotificationHandler<TNotification>>()
            .ToList();

        // Sequencial de propósito: a ordem de registro é a ordem de
        // execução, e a exceção de um handler interrompe os seguintes e
        // propaga para quem publicou (ex.: Outbox agenda o retry).
        foreach (var handler in handlers)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await handler.Handle(notification, cancellationToken);
        }
    }
}
