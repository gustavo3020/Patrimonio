using Microsoft.Extensions.Logging;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Investimentos.Application.Opcoes.Commands.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Mappers;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Investimentos.Application.Opcoes.Commands.Services;

/// <summary>
/// Implementa as operações de escrita disponíveis para operações.
/// </summary>
internal sealed class OperacaoCommandService(
    IOperacaoCommandRepository commandRepository,
    IOperacaoQueryRepository queryRepository,
    ILogger<OperacaoCommandService> logger) : IOperacaoCommandService
{
    /// <inheritdoc />
    public async Task<OperacaoDetalheDto> CriarAsync(OperacaoCriacaoDto dto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Criando operação.");

        var entidade = Operacao.Criar(
            dto.EstrategiaId,
            dto.Data,
            dto.TipoOpcao,
            dto.TipoNegociacao,
            dto.Opcao,
            dto.Vencimento,
            new Dinheiro(dto.Strike),
            dto.Quantidade,
            new Dinheiro(dto.Preco),
            new Dinheiro(dto.Liquidacao),
            new Dinheiro(dto.Registro),
            new Dinheiro(dto.Emolumentos),
            new Dinheiro(dto.Corretagem),
            new Dinheiro(dto.Iss));

        commandRepository.Adicionar(entidade);

        await commandRepository.SalvarAsync(cancellationToken);

        var entidadeDetalhe = await queryRepository.ObterPorIdAsync(entidade.Id, cancellationToken);

        return OperacaoMapper.Mapear(entidadeDetalhe!);
    }

    /// <inheritdoc />
    public async Task AlterarAsync(int operacaoId, OperacaoAlteracaoDto dto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Alterando operação {OperacaoId}.", operacaoId);

        var entidade = await commandRepository.ObterPorIdAsync(operacaoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Operação com Id {operacaoId} não encontrada.");

        entidade.Alterar(
            dto.Data,
            dto.TipoOpcao,
            dto.TipoNegociacao,
            dto.Opcao,
            dto.Vencimento,
            new Dinheiro(dto.Strike),
            dto.Quantidade,
            new Dinheiro(dto.Preco),
            new Dinheiro(dto.Liquidacao),
            new Dinheiro(dto.Registro),
            new Dinheiro(dto.Emolumentos),
            new Dinheiro(dto.Corretagem),
            new Dinheiro(dto.Iss),
            dto.Encerramento,
            dto.Exercido);

        await commandRepository.SalvarAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task ExcluirAsync(int operacaoId, CancellationToken cancellationToken)
    {
        logger.LogInformation("Excluindo operação {OperacaoId}.", operacaoId);

        var entidade = await commandRepository.ObterPorIdAsync(operacaoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Operação com Id {operacaoId} não encontrada.");

        commandRepository.Remover(entidade);

        await commandRepository.SalvarAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<OperacaoDetalheDto> FecharAsync(
        int operacaoId,
        OperacaoFechamentoDto dto,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Fechando operação {OperacaoId}.", operacaoId);

        var entidade = await commandRepository.ObterPorIdAsync(operacaoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException($"Operação com Id {operacaoId} não encontrada.");

        entidade.Fechar(dto.DataEncerramento, dto.Exercido);

        var tipoNegociacaoFechamento =
            entidade.TipoNegociacao == TipoNegociacao.Venda
                ? TipoNegociacao.Compra
                : TipoNegociacao.Venda;

        var novaOperacao = Operacao.Criar(
            entidade.EstrategiaId,
            dto.DataEncerramento,
            entidade.TipoOpcao,
            tipoNegociacaoFechamento,
            entidade.Opcao,
            entidade.Vencimento,
            entidade.Strike,
            entidade.Quantidade,
            new Dinheiro(dto.Preco),
            new Dinheiro(dto.Liquidacao),
            new Dinheiro(dto.Registro),
            new Dinheiro(dto.Emolumentos),
            new Dinheiro(dto.Corretagem),
            new Dinheiro(dto.Iss),
            dto.DataEncerramento,
            dto.Exercido);

        commandRepository.Adicionar(novaOperacao);

        await commandRepository.SalvarAsync(cancellationToken);

        var entidadeDetalhe = await queryRepository.ObterPorIdAsync(novaOperacao.Id, cancellationToken);

        return OperacaoMapper.Mapear(entidadeDetalhe!);
    }
}
