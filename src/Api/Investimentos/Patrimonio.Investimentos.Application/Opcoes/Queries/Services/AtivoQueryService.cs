using Microsoft.Extensions.Logging;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Application.Opcoes.Mappers;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Services;

/// <summary>
/// Implementa as operações de leitura disponíveis para ativos.
/// </summary>
internal sealed class AtivoQueryService(
    IAtivoQueryRepository queryRepository,
    ILogger<AtivoQueryService> logger) : IAtivoQueryService
{
    /// <inheritdoc />
    public async Task<IReadOnlyCollection<AtivoListaDto>> ListarAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Listando ativos.");

        var ativos = await queryRepository.ListarAsync(cancellationToken);

        return [.. ativos.Select(AtivoMapper.Mapear)];
    }

    /// <inheritdoc />
    public async Task<AtivoDetalheDto> ObterPorIdAsync(int ativoId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obtendo ativo por ID {AtivoId}.", ativoId);

        var ativo = await queryRepository.ObterPorIdAsync(ativoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Ativo com Id {ativoId} não encontrado.");

        return AtivoMapper.Mapear(ativo);
    }
}
