using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Application;
using Patrimonio.Investimentos.Infrastructure;

namespace Patrimonio.Investimentos.Api;

/// <summary>
/// Contém os registros de injeção de dependência do módulo.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços do módulo no contêiner de injeção de dependência.
    /// </summary>
    /// <param name="services">Contêiner de serviços da aplicação.</param>
    /// <param name="configuration">Configuração da aplicação.</param>
    /// <returns>O contêiner de serviços configurado.</returns>
    public static IServiceCollection AddInvestimentosModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Application e Infrastructure
        services.AddInvestimentosApplication()
                .AddInvestimentosInfrastructure(configuration);

        // Controllers
        services.AddControllers()
                .AddApplicationPart(typeof(DependencyInjection).Assembly);

        return services;
    }
}
