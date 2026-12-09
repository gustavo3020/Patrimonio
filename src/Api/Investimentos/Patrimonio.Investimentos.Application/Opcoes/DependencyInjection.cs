using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Application.Opcoes.Commands.Services;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Services;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Application.Opcoes;

/// <summary>
/// Contém os registros de injeção de dependência da funcionalidade de opções.
/// </summary>
internal static class DependencyInjection
{
    /// <summary>
    /// Registra os serviços da funcionalidade de opções no contêiner de injeção de dependência.
    /// </summary>
    /// <param name="services">Contêiner de serviços da aplicação.</param>
    /// <returns>O contêiner de serviços configurado.</returns>
    internal static IServiceCollection AddOpcoesApplication(this IServiceCollection services)
    {
        // Ativo
        services.AddScoped<IAtivoCommandService, AtivoCommandService>()
                .AddScoped<IAtivoQueryService, AtivoQueryService>();

        // Estrategia
        services.AddScoped<IEstrategiaCommandService, EstrategiaCommandService>()
                .AddScoped<IEstrategiaOpcoesCriacaoService, EstrategiaOpcoesCriacaoService>()
                .AddScoped<IEstrategiaQueryService, EstrategiaQueryService>();

        // Operacao
        services.AddScoped<IOperacaoCommandService, OperacaoCommandService>()
                .AddScoped<IOperacaoQueryService, OperacaoQueryService>();

        return services;
    }
}
