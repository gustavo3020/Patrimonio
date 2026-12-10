using Microsoft.Extensions.Logging;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Investimentos.Application.Opcoes.Commands.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Mappers;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Investimentos.Application.Opcoes.Commands.Services;

/// <summary>
/// Implementa as operações de escrita disponíveis para estratégias.
/// </summary>
internal sealed class EstrategiaCommandService(
    IEstrategiaCommandRepository commandRepository,
    IEstrategiaQueryRepository queryRepository,
    ILogger<EstrategiaCommandService> logger) : IEstrategiaCommandService
{
    /// <inheritdoc />
    public async Task<EstrategiaDetalheDto> CriarAsync(EstrategiaCriacaoDto dto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Criando estratégia.");

        var entidade = Estrategia.Criar(dto.AtivoId, new Descricao(dto.Descricao), dto.DataInicio);

        commandRepository.Adicionar(entidade);

        await commandRepository.SalvarAsync(cancellationToken);

        var entidadeDetalhe = await queryRepository.ObterPorIdAsync(entidade.Id, cancellationToken);

        return EstrategiaMapper.Mapear(entidadeDetalhe!);
    }

    /// <inheritdoc />
    public async Task AlterarAsync(int estrategiaId, EstrategiaAlteracaoDto dto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Alterando estratégia {EstrategiaId}.", estrategiaId);

        var entidade = await commandRepository.ObterPorIdAsync(estrategiaId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Estratégia com Id {estrategiaId} não encontrada.");

        entidade.Alterar(dto.AtivoId, new Descricao(dto.Descricao), dto.DataInicio);

        await commandRepository.SalvarAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task ExcluirAsync(int estrategiaId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Excluindo estratégia {EstrategiaId}.", estrategiaId);

        var entidade = await commandRepository.ObterPorIdAsync(estrategiaId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Estratégia com Id {estrategiaId} não encontrada.");

        commandRepository.Remover(entidade);

        await commandRepository.SalvarAsync(cancellationToken);
    }
}
