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
/// Implementa as operações de escrita disponíveis para ativos.
/// </summary>
internal sealed class AtivoCommandService(
    IAtivoCommandRepository commandRepository,
    IAtivoQueryRepository queryRepository,
    ILogger<AtivoCommandService> logger) : IAtivoCommandService
{
    /// <inheritdoc />
    public async Task<AtivoDetalheDto> CriarAsync(AtivoCriacaoDto dto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Criando ativo.");

        var entidade = Ativo.Criar(
            new Nome(dto.Nome),
            new Descricao(dto.Ticker));

        commandRepository.Adicionar(entidade);

        await commandRepository.SalvarAsync(cancellationToken);

        var entidadeDetalhe = await queryRepository.ObterPorIdAsync(entidade.Id, cancellationToken);

        return AtivoMapper.Mapear(entidadeDetalhe!);
    }

    /// <inheritdoc />
    public async Task AlterarAsync(int ativoId, AtivoAlteracaoDto dto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Alterando ativo {AtivoId}.", ativoId);

        var entidade = await commandRepository.ObterPorIdAsync(ativoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Ativo com Id {ativoId} não encontrado.");

        entidade.Alterar(
            new Nome(dto.Nome),
            new Descricao(dto.Ticker));

        await commandRepository.SalvarAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task ExcluirAsync(int ativoId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Excluindo ativo {AtivoId}.", ativoId);

        var entidade = await commandRepository.ObterPorIdAsync(ativoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Ativo com Id {ativoId} não encontrado.");

        commandRepository.Remover(entidade);

        await commandRepository.SalvarAsync(cancellationToken);
    }
}
