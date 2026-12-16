using System.Reflection;
using Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Messaging;

public static class DispatcherServiceCollectionExtensions
{
    /// <summary>
    /// Registra o dispatcher próprio e, por varredura do assembly informado,
    /// todos os <see cref="IRequestHandler{TRequest,TResponse}"/> e
    /// <see cref="INotificationHandler{TNotification}"/> concretos.
    /// Handlers e dispatcher são Scoped: vivem no escopo da requisição,
    /// junto com repositórios e sessão de banco.
    /// Os behaviors do pipeline são registrados separadamente, na ordem em
    /// que devem envolver o handler (o primeiro é o mais externo).
    /// </summary>
    public static IServiceCollection AddDispatcher(
        this IServiceCollection services,
        Assembly assembly)
    {
        services.AddScoped<IDispatcher, Dispatcher>();
        services.AddScoped<ISender>(sp => sp.GetRequiredService<IDispatcher>());
        services.AddScoped<IPublisher>(sp => sp.GetRequiredService<IDispatcher>());

        foreach (var type in assembly.GetTypes())
        {
            if (type is not { IsClass: true, IsAbstract: false })
                continue;

            foreach (var contract in type.GetInterfaces())
            {
                if (!contract.IsGenericType)
                    continue;

                var definition = contract.GetGenericTypeDefinition();
                if (definition == typeof(IRequestHandler<,>) ||
                    definition == typeof(INotificationHandler<>))
                {
                    services.AddScoped(contract, type);
                }
            }
        }

        return services;
    }
}
