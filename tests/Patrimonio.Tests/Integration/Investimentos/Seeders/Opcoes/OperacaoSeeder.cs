using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;
using Patrimonio.Tests.Integration.Base;

namespace Patrimonio.Tests.Integration.Investimentos.Seeders.Opcoes;

/// <summary>
/// Fornece os dados base de operações necessários aos testes de integração.
/// </summary>
internal sealed class OperacaoSeeder(
    IOperacaoCommandService commandService,
    IOperacaoQueryService queryService)
{
    public async Task SeedAsync(BaseData data)
    {
        OperacaoDetalheDto operacao;

        try
        {
            operacao = await queryService.ObterPorIdAsync(1, TestContext.Current.CancellationToken);
        }
        catch (RecursoNaoEncontradoException)
        {
            var operacaoDto = Criar(data.Estrategia.Id);

            operacao = await commandService.CriarAsync(operacaoDto, TestContext.Current.CancellationToken);
        }

        data.Operacao = operacao;
    }

    private static OperacaoCriacaoDto Criar(int estrategiaId)
    {
        return new OperacaoCriacaoDto
        {
            Data = DateOnly.FromDateTime(DateTime.Now),
            TipoOpcao = TipoOpcao.Call,
            TipoNegociacao = TipoNegociacao.Venda,
            Opcao = "PETRA255",
            Vencimento = DateOnly.FromDateTime(DateTime.Now.AddMonths(1)),
            Strike = 25.50m,
            Quantidade = 100,
            Preco = 1.50m,
            Liquidacao = 0.02m,
            Registro = 0.04m,
            Emolumentos = 0.02m,
            Corretagem = 4.00m,
            Iss = 0.45m,
            EstrategiaId = estrategiaId
        };
    }
}
