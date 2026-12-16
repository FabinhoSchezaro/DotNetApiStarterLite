using Application.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // Dispatcher próprio (sem biblioteca externa): registra handlers por
        // varredura do assembly. Nesta versão lite não há behaviors de
        // pipeline (logging/validação/transação/retry são da versão completa);
        // a validação de entrada é feita nos handlers/endpoints.
        services.AddDispatcher(assembly);
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
