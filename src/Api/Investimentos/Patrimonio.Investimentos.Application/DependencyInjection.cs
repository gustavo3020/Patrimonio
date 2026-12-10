using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Application.Opcoes;

namespace Patrimonio.Investimentos.Application;

/// <summary>
/// Contém os registros de injeção de dependência da camada Application.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da camada Application no contêiner de injeção de dependência.
    /// </summary>
    /// <param name="services">Contêiner de serviços da aplicação.</param>
    /// <returns>O contêiner de serviços configurado.</returns>
    public static IServiceCollection AddInvestimentosApplication(this IServiceCollection services)
    {
        services.AddOpcoesApplication();

        return services;
    }
}
