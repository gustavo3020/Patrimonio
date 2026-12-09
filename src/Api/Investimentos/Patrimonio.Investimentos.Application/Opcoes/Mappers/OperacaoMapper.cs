using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Application.Opcoes.Mappers;

/// <summary>
/// Realiza o mapeamento de operações para seus respectivos DTOs.
/// </summary>
internal static class OperacaoMapper
{
    public static OperacaoListaDto Mapear(OperacaoListaReadModel operacao)
    {
        return new OperacaoListaDto
        {
            Id = operacao.Id,
            Data = operacao.Data,
            TipoOpcao = operacao.TipoOpcao,
            TipoNegociacao = operacao.TipoNegociacao,
            Opcao = operacao.Opcao,
            Vencimento = operacao.Vencimento,
            Strike = operacao.Strike,
            Quantidade = operacao.Quantidade,
            Preco = operacao.Preco,
            ValorBruto = operacao.ValorBruto,
            Liquidacao = operacao.Liquidacao,
            Registro = operacao.Registro,
            Emolumentos = operacao.Emolumentos,
            Corretagem = operacao.Corretagem,
            Iss = operacao.Iss,
            ValorLiquido = operacao.ValorLiquido,
            Encerramento = operacao.Encerramento,
            Exercido = operacao.Exercido,
            DataCriacao = operacao.DataCriacao,
            DataAlteracao = operacao.DataAlteracao
        };
    }

    public static OperacaoDetalheDto Mapear(OperacaoDetalheReadModel operacao)
    {
        return new OperacaoDetalheDto
        {
            Id = operacao.Id,
            Data = operacao.Data,
            TipoOpcao = operacao.TipoOpcao,
            TipoNegociacao = operacao.TipoNegociacao,
            Opcao = operacao.Opcao,
            Vencimento = operacao.Vencimento,
            Strike = operacao.Strike,
            Quantidade = operacao.Quantidade,
            Preco = operacao.Preco,
            Liquidacao = operacao.Liquidacao,
            Registro = operacao.Registro,
            Emolumentos = operacao.Emolumentos,
            Corretagem = operacao.Corretagem,
            Iss = operacao.Iss,
            Encerramento = operacao.Encerramento,
            Exercido = operacao.Exercido,
            EstrategiaId = operacao.EstrategiaId,
            DataCriacao = operacao.DataCriacao,
            DataAlteracao = operacao.DataAlteracao
        };
    }
}
