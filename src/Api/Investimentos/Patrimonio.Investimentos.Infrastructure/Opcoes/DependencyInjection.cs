using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Infrastructure.Exceptions;
using Patrimonio.Investimentos.Application.Opcoes.Commands.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Lookups.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Infrastructure.Opcoes.Commands;
using Patrimonio.Investimentos.Infrastructure.Opcoes.Exceptions;
using Patrimonio.Investimentos.Infrastructure.Opcoes.Lookups;
using Patrimonio.Investimentos.Infrastructure.Opcoes.Queries;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes;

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
    public static IServiceCollection AddAtivosInfrastructure(this IServiceCollection services)
    {
        // Repositórios
        services.AddScoped<IAtivoCommandRepository, AtivoCommandRepository>()
                .AddScoped<IAtivoLookupRepository, AtivoLookupRepository>()
                .AddScoped<IAtivoQueryRepository, AtivoQueryRepository>()
                .AddScoped<IEstrategiaCommandRepository, EstrategiaCommandRepository>()
                .AddScoped<IEstrategiaQueryRepository, EstrategiaQueryRepository>()
                .AddScoped<IOperacaoCommandRepository, OperacaoCommandRepository>()
                .AddScoped<IOperacaoQueryRepository, OperacaoQueryRepository>();

        // Tradutor
        services.AddScoped<IConstraintTranslator, AtivoConstraintTranslator>()
                .AddScoped<IConstraintTranslator, EstrategiaConstraintTranslator>()
                .AddScoped<IConstraintTranslator, OperacaoConstraintTranslator>();

        return services;
    }
}
