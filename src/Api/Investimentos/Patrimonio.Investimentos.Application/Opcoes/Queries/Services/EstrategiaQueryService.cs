using Microsoft.Extensions.Logging;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Application.Opcoes.Mappers;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Services;

/// <summary>
/// Implementa as operações de leitura disponíveis para estratégias.
/// </summary>
internal sealed class EstrategiaQueryService(
    IEstrategiaQueryRepository queryRepository,
    ILogger<EstrategiaQueryService> logger) : IEstrategiaQueryService
{
    /// <inheritdoc />
    public async Task<IReadOnlyCollection<EstrategiaListaDto>> ListarAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Listando estratégias.");

        var estrategias = await queryRepository.ListarAsync(cancellationToken);

        return [.. estrategias.Select(EstrategiaMapper.Mapear)];
    }

    /// <inheritdoc />
    public async Task<EstrategiaDetalheDto> ObterPorIdAsync(int estrategiaId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obtendo estratégia por ID {EstrategiaId}.", estrategiaId);

        var estrategia = await queryRepository.ObterPorIdAsync(estrategiaId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Estratégia com Id {estrategiaId} não encontrada.");

        return EstrategiaMapper.Mapear(estrategia);
    }
}
