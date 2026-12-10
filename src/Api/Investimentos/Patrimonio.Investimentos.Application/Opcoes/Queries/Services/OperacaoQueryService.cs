using Microsoft.Extensions.Logging;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Application.Opcoes.Mappers;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Services;

/// <summary>
/// Implementa as operações de leitura disponíveis para operações.
/// </summary>
internal sealed class OperacaoQueryService(
    IOperacaoQueryRepository queryRepository,
    ILogger<OperacaoQueryService> logger) : IOperacaoQueryService
{
    /// <inheritdoc />
    public async Task<IReadOnlyCollection<OperacaoListaDto>> ListarAsync(int? estrategiaId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Listando operações para a estratégia ID {EstrategiaId}.", estrategiaId);

        var operacoes = await queryRepository.ListarAsync(estrategiaId, cancellationToken);

        return [.. operacoes.Select(OperacaoMapper.Mapear)];
    }

    /// <inheritdoc />
    public async Task<OperacaoDetalheDto> ObterPorIdAsync(int operacaoId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Obtendo operação por ID {OperacaoId}.", operacaoId);

        var operacao = await queryRepository.ObterPorIdAsync(operacaoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Operação com Id {operacaoId} não encontrada.");

        return OperacaoMapper.Mapear(operacao);
    }
}
