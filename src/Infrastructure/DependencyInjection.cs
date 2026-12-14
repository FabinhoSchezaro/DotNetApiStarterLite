using Application.Abstractions.Persistence;
using Application.Abstractions.Security;
using Infrastructure.Authentication;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Data;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDbConnection>(sp =>
        {
            var connection = new NpgsqlConnection(configuration.GetConnectionString("DefaultConnection"));

            connection.Open();
            return connection;
        });

        services.AddHttpContextAccessor();

        services.AddScoped<IDbSession, DbSession>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        services.AddRepositories();
        services.AddLogging();

        return services;
    }
}
