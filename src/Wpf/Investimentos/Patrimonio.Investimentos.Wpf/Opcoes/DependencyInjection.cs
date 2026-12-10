using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Investimentos.Wpf.Opcoes.Navigation;
using Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;
using Patrimonio.Wpf.Core.Http;

namespace Patrimonio.Investimentos.Wpf.Opcoes;

/// <summary>
/// Contém os registros de injeção de dependência da funcionalidade de ativos.
/// </summary>
internal static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da funcionalidade de ativos no contêiner de injeção de dependência.
    /// </summary>
    /// <param name="services">Contêiner de serviços da aplicação.</param>
    /// <returns>O contêiner de serviços configurado.</returns>
    public static IServiceCollection AddOpcoesWpf(this IServiceCollection services)
    {
        // HTTP Clients
        services.AddHttpClient<AtivoHttpClient>().AddHttpMessageHandler<ApiResponseHandler>();
        services.AddHttpClient<EstrategiaHttpClient>().AddHttpMessageHandler<ApiResponseHandler>();
        services.AddHttpClient<OperacaoHttpClient>().AddHttpMessageHandler<ApiResponseHandler>();

        // ViewModels
        services.AddTransient<AtivoAlteracaoViewModel>();
        services.AddTransient<AtivoCriacaoViewModel>();
        services.AddTransient<AtivoListaViewModel>();
        services.AddTransient<EstrategiaAlteracaoViewModel>();
        services.AddTransient<EstrategiaCriacaoViewModel>();
        services.AddTransient<EstrategiaListaViewModel>();
        services.AddTransient<OperacaoAlteracaoViewModel>();
        services.AddTransient<OperacaoCriacaoViewModel>();
        services.AddTransient<OperacaoFechamentoViewModel>();
        services.AddTransient<OperacaoListaViewModel>();

        // Navigation
        services.AddSingleton<AtivoNavigation>();
        services.AddSingleton<EstrategiaNavigation>();
        services.AddSingleton<OperacaoNavigation>();

        return services;
    }
}
