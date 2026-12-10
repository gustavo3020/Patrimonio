using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Wpf.Navigation;
using Patrimonio.Investimentos.Wpf.Opcoes;

namespace Patrimonio.Investimentos.Wpf;

/// <summary>
/// Contém os registros de injeção de dependência da camada WPF.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da camada WPF no contêiner de injeção de dependência.
    /// </summary>
    /// <param name="services">Contêiner de serviços da aplicação.</param>
    /// <returns>O contêiner de serviços configurado.</returns>
    public static IServiceCollection AddInvestimentosModule(this IServiceCollection services)
    {
        // Funcionalidades
        services.AddOpcoesWpf();

        // Navegação
        services.AddSingleton<InvestimentosNavigation>();

        return services;
    }
}
