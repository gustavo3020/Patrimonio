using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Infrastructure.Exceptions;
using Patrimonio.Infrastructure.Persistence.Interceptors;
using Patrimonio.Investimentos.Infrastructure.Opcoes;
using Patrimonio.Investimentos.Infrastructure.Persistence;

namespace Patrimonio.Investimentos.Infrastructure;

/// <summary>
/// Contém os registros de injeção de dependência da camada Infrastructure.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da camada Infrastructure no contêiner de injeção de dependência.
    /// </summary>
    /// <param name="services">Contêiner de serviços da aplicação.</param>
    /// <param name="configuration">Configuração da aplicação.</param>
    /// <returns>O contêiner de serviços configurado.</returns>
    public static IServiceCollection AddInvestimentosInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // String de conexão
        var connectionString = configuration.GetConnectionString("DatabaseConnectionString");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ConfiguracaoInvalidaException("Connection string 'DatabaseConnectionString' não configurada.");

        // Serviços compartilhados
        services.AddScoped<DatabaseConstraintTranslator>();
        services.AddScoped<DatabaseExceptionInterceptor>();

        // DbContext
        services.AddDbContext<InvestimentosDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(connectionString, b =>
            {
                b.MigrationsHistoryTable("__EFMigrationsHistory", "investimentos");
            });

            options.AddInterceptors(
                serviceProvider.GetRequiredService<DatabaseExceptionInterceptor>());
        });

        // Funcionalidades
        services.AddAtivosInfrastructure();

        return services;
    }
}
