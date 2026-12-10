using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;

internal static class OperacaoDtoBuilder
{
    public static OperacaoCriacaoDto Criar(int estrategiaId)
    {
        return new OperacaoCriacaoDto
        {
            Data = new DateOnly(2026, 12, 01),
            TipoOpcao = TipoOpcao.Call,
            TipoNegociacao = TipoNegociacao.Venda,
            Opcao = "OPCAO123",
            Vencimento = new DateOnly(2026, 12, 31),
            Strike = 100.50m,
            Quantidade = 100,
            Preco = 5.25m,
            Liquidacao = 0.50m,
            Registro = 1.00m,
            Emolumentos = 0.50m,
            Corretagem = 2.00m,
            Iss = 0.10m,
            EstrategiaId = estrategiaId
        };
    }

    public static OperacaoAlteracaoDto Alterar()
    {
        return new OperacaoAlteracaoDto
        {
            Data = new DateOnly(2026, 12, 02),
            TipoOpcao = TipoOpcao.Put,
            TipoNegociacao = TipoNegociacao.Compra,
            Opcao = "OPCAO456",
            Vencimento = new DateOnly(2026, 12, 25),
            Strike = 90.50m,
            Quantidade = 200,
            Preco = 2.25m,
            Liquidacao = 0.60m,
            Registro = 1.20m,
            Emolumentos = 0.60m,
            Corretagem = 4.00m,
            Iss = 0.20m,
            Encerramento = new DateOnly(2026, 12, 15),
            Exercido = false
        };
    }

    public static OperacaoFechamentoDto Fechar()
    {
        return new OperacaoFechamentoDto
        {
            DataEncerramento = new DateOnly(2026, 12, 02),
            Preco = 4.50m,
            Liquidacao = 0.80m,
            Registro = 1.60m,
            Emolumentos = 0.80m,
            Corretagem = 4.50m,
            Iss = 0.40m,
            Exercido = false
        };
    }
}
