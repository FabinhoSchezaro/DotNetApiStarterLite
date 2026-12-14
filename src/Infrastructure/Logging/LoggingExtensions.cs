using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Infrastructure.Logging;

public static class LoggingExtensions
{
    public static IServiceCollection AddLogging(this IServiceCollection services)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        services.AddLogging(loggingBuilder =>
            loggingBuilder.AddSerilog(dispose: true));

        return services;
    }
}
